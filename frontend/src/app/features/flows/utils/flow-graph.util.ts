import { FlowEdge } from '../models/flow-edge.model';
import { EvaluatorKind } from '../models/evaluator-kind.model';
import { FlowNode } from '../models/flow-node.model';
import { Flow } from '../models/flow.model';
import { NodeKind } from '../models/node-kind.model';
import { nodeWidth } from './flow-layout.util';

const NEW_NODE_GAP = 90;
const NEW_NODE_Y_START = 80;
const SOURCE_PREFIX = 'out-';
const TARGET_PREFIX = 'in-';
const ANSWER_SEPARATOR = '::';
const DEFAULT_ANSWERS = ['Yes', 'No'];

export interface SourceConnector {
  nodeId: string;
  answer: string | null;
}

export function sourceConnectorId(nodeId: string, answer: string | null = null): string {
  return answer === null ? SOURCE_PREFIX + nodeId : SOURCE_PREFIX + nodeId + ANSWER_SEPARATOR + answer;
}

export function targetConnectorId(nodeId: string): string {
  return TARGET_PREFIX + nodeId;
}

export function parseSourceConnector(connectorId: string): SourceConnector {
  const body = connectorId.slice(SOURCE_PREFIX.length);
  const separatorIndex = body.indexOf(ANSWER_SEPARATOR);

  if (separatorIndex < 0) {
    return { nodeId: body, answer: null };
  }

  return {
    nodeId: body.slice(0, separatorIndex),
    answer: body.slice(separatorIndex + ANSWER_SEPARATOR.length),
  };
}

export function parseTargetConnector(connectorId: string): string {
  return connectorId.slice(TARGET_PREFIX.length);
}

export function isEditableKind(kind: NodeKind): boolean {
  return kind === 'AddPrompt' || kind === 'RunPrompt' || kind === 'Condition';
}

export function addNode(flow: Flow, kind: NodeKind): Flow {
  const node: FlowNode = {
    id: newId(),
    kind,
    promptText: '',
    x: Math.max(0, ...flow.nodes.map((existing) => existing.x + nodeWidth(existing))) + NEW_NODE_GAP,
    y: NEW_NODE_Y_START,
    answers: kind === 'Condition' ? [...DEFAULT_ANSWERS] : [],
    evaluator: 'Anthropic',
  };

  return { ...flow, nodes: [...flow.nodes, node] };
}

export function removeNodes(flow: Flow, nodeIds: string[]): Flow {
  const removable = new Set(
    flow.nodes.filter((node) => isEditableKind(node.kind) && nodeIds.includes(node.id)).map((node) => node.id),
  );

  return {
    ...flow,
    nodes: flow.nodes.filter((node) => !removable.has(node.id)),
    edges: flow.edges.filter(
      (edge) => !removable.has(edge.sourceNodeId) && !removable.has(edge.targetNodeId),
    ),
  };
}

export function removeEdges(flow: Flow, edgeIds: string[]): Flow {
  return { ...flow, edges: flow.edges.filter((edge) => !edgeIds.includes(edge.id)) };
}

export function connectNodes(
  flow: Flow,
  sourceNodeId: string,
  targetNodeId: string,
  answer: string | null = null,
): Flow {
  if (sourceNodeId === targetNodeId) {
    return flow;
  }

  const kept = flow.edges.filter((edge) => !(edge.sourceNodeId === sourceNodeId && edge.answer === answer));
  const added: FlowEdge = { id: newId(), sourceNodeId, targetNodeId, answer };

  return { ...flow, edges: [...kept, added] };
}

export function moveNode(flow: Flow, nodeId: string, x: number, y: number): Flow {
  return updateNode(flow, nodeId, { x, y });
}

export function changePromptText(flow: Flow, nodeId: string, promptText: string): Flow {
  return updateNode(flow, nodeId, { promptText });
}

export function addAnswer(flow: Flow, nodeId: string): Flow {
  const node = flow.nodes.find((candidate) => candidate.id === nodeId);

  if (!node) {
    return flow;
  }

  let number = node.answers.length + 1;
  while (node.answers.includes(`Answer ${number}`)) {
    number++;
  }

  return updateNode(flow, nodeId, { answers: [...node.answers, `Answer ${number}`] });
}

export function renameAnswer(flow: Flow, nodeId: string, index: number, text: string): Flow {
  const node = flow.nodes.find((candidate) => candidate.id === nodeId);

  if (!node || index < 0 || index >= node.answers.length) {
    return flow;
  }

  const previous = node.answers[index];
  const renamed = updateNode(flow, nodeId, {
    answers: node.answers.map((answer, position) => (position === index ? text : answer)),
  });

  return {
    ...renamed,
    edges: renamed.edges.map((edge) =>
      edge.sourceNodeId === nodeId && edge.answer === previous ? { ...edge, answer: text } : edge,
    ),
  };
}

export function removeAnswer(flow: Flow, nodeId: string, index: number): Flow {
  const node = flow.nodes.find((candidate) => candidate.id === nodeId);

  if (!node || index < 0 || index >= node.answers.length) {
    return flow;
  }

  const removed = node.answers[index];
  const updated = updateNode(flow, nodeId, { answers: node.answers.filter((_, position) => position !== index) });

  return {
    ...updated,
    edges: updated.edges.filter((edge) => !(edge.sourceNodeId === nodeId && edge.answer === removed)),
  };
}

function updateNode(flow: Flow, nodeId: string, changes: Partial<FlowNode>): Flow {
  return {
    ...flow,
    nodes: flow.nodes.map((node) => (node.id === nodeId ? { ...node, ...changes } : node)),
  };
}

export function changeEvaluator(flow: Flow, nodeId: string, evaluator: EvaluatorKind): Flow {
  return updateNode(flow, nodeId, { evaluator });
}

export function newId(): string {
  const bytes = new Uint8Array(16);
  crypto.getRandomValues(bytes);
  bytes[6] = (bytes[6] & 0x0f) | 0x40;
  bytes[8] = (bytes[8] & 0x3f) | 0x80;
  const hex = Array.from(bytes, (byte) => byte.toString(16).padStart(2, '0')).join('');
  return `${hex.slice(0, 8)}-${hex.slice(8, 12)}-${hex.slice(12, 16)}-${hex.slice(16, 20)}-${hex.slice(20)}`;
}
