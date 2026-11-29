import { Flow } from '../models/flow.model';
import {
  addAnswer,
  addNode,
  changeEvaluator,
  changePromptText,
  connectNodes,
  moveNode,
  newId,
  parseSourceConnector,
  parseTargetConnector,
  removeAnswer,
  removeEdges,
  removeNodes,
  renameAnswer,
  sourceConnectorId,
  targetConnectorId,
} from './flow-graph.util';

describe('flow-graph util', () => {
  const baseFlow = (): Flow => ({
    revision: 0,
    nodes: [
      { id: 'in', kind: 'Input', promptText: '', x: 0, y: 0, answers: [], evaluator: 'Anthropic' },
      { id: 'p1', kind: 'RunPrompt', promptText: 'Answer', x: 0, y: 100, answers: [], evaluator: 'Anthropic' },
      { id: 'out', kind: 'Output', promptText: '', x: 0, y: 200, answers: [], evaluator: 'Anthropic' },
    ],
    edges: [
      { id: 'e1', sourceNodeId: 'in', targetNodeId: 'p1', answer: null },
      { id: 'e2', sourceNodeId: 'p1', targetNodeId: 'out', answer: null },
    ],
  });

  const conditionFlow = (): Flow => ({
    revision: 0,
    nodes: [
      { id: 'in', kind: 'Input', promptText: '', x: 0, y: 0, answers: [], evaluator: 'Anthropic' },
      { id: 'c1', kind: 'Condition', promptText: 'Mood?', x: 0, y: 100, answers: ['happy', 'sad'], evaluator: 'Anthropic' },
      { id: 'out', kind: 'Output', promptText: '', x: 0, y: 200, answers: [], evaluator: 'Anthropic' },
    ],
    edges: [
      { id: 'e1', sourceNodeId: 'in', targetNodeId: 'c1', answer: null },
      { id: 'e2', sourceNodeId: 'c1', targetNodeId: 'out', answer: 'happy' },
      { id: 'e3', sourceNodeId: 'c1', targetNodeId: 'out', answer: 'sad' },
    ],
  });

  it('should add a prompt node of the chosen kind', () => {
    const result = addNode(baseFlow(), 'AddPrompt');

    expect(result.nodes.length).toBe(4);
    expect(result.nodes[3].kind).toBe('AddPrompt');
    expect(result.nodes[3].answers).toEqual([]);
  });

  it('should add a condition node with two default answers', () => {
    const result = addNode(baseFlow(), 'Condition');

    expect(result.nodes[3].kind).toBe('Condition');
    expect(result.nodes[3].answers).toEqual(['Yes', 'No']);
    expect(result.nodes[3].evaluator).toBe('Anthropic');
  });

  it('should keep the saved revision when a step is removed', () => {
    const flow = { ...baseFlow(), revision: 7 };

    expect(removeNodes(flow, ['p1']).revision).toBe(7);
  });

  it('should remove a prompt node and the edges touching it', () => {
    const result = removeNodes(baseFlow(), ['p1']);

    expect(result.nodes.map((node) => node.id)).toEqual(['in', 'out']);
    expect(result.edges).toEqual([]);
  });

  it('should never remove the input or output node', () => {
    const result = removeNodes(baseFlow(), ['in', 'out']);

    expect(result.nodes.length).toBe(3);
  });

  it('should remove edges by id', () => {
    const result = removeEdges(baseFlow(), ['e1']);

    expect(result.edges.map((edge) => edge.id)).toEqual(['e2']);
  });

  it('should replace an existing connection from the same source', () => {
    const flow = removeEdges(baseFlow(), ['e2']);

    const result = connectNodes(flow, 'in', 'out');

    expect(result.edges.map((edge) => [edge.sourceNodeId, edge.targetNodeId])).toEqual([['in', 'out']]);
  });

  it('should allow several connections into the same target', () => {
    const result = connectNodes(conditionFlow(), 'in', 'out');

    expect(result.edges.filter((edge) => edge.targetNodeId === 'out').length).toBe(3);
  });

  it('should replace only the connection of the same answer', () => {
    const result = connectNodes(conditionFlow(), 'c1', 'in', 'happy');

    const fromCondition = result.edges.filter((edge) => edge.sourceNodeId === 'c1');
    expect(fromCondition.map((edge) => [edge.answer, edge.targetNodeId])).toEqual([
      ['sad', 'out'],
      ['happy', 'in'],
    ]);
  });

  it('should ignore a connection from a node to itself', () => {
    const flow = baseFlow();

    expect(connectNodes(flow, 'p1', 'p1')).toBe(flow);
  });

  it('should move a node', () => {
    const result = moveNode(baseFlow(), 'p1', 50, 60);

    expect(result.nodes[1]).toMatchObject({ x: 50, y: 60 });
  });

  it('should change the prompt text of a node', () => {
    const result = changePromptText(baseFlow(), 'p1', 'New text');

    expect(result.nodes[1].promptText).toBe('New text');
  });

  it('should add an answer with a unique name', () => {
    const result = addAnswer(conditionFlow(), 'c1');

    expect(result.nodes[1].answers).toEqual(['happy', 'sad', 'Answer 3']);
  });

  it('should rename an answer together with its connection', () => {
    const result = renameAnswer(conditionFlow(), 'c1', 0, 'glad');

    expect(result.nodes[1].answers).toEqual(['glad', 'sad']);
    expect(result.edges.find((edge) => edge.id === 'e2')?.answer).toBe('glad');
    expect(result.edges.find((edge) => edge.id === 'e3')?.answer).toBe('sad');
  });

  it('should remove an answer together with its connection', () => {
    const result = removeAnswer(conditionFlow(), 'c1', 1);

    expect(result.nodes[1].answers).toEqual(['happy']);
    expect(result.edges.map((edge) => edge.id)).toEqual(['e1', 'e2']);
  });

  it('should change the evaluator of a condition node', () => {
    const result = changeEvaluator(conditionFlow(), 'c1', 'Jev');

    expect(result.nodes[1].evaluator).toBe('Jev');
    expect(result.nodes[0].evaluator).toBe('Anthropic');
  });

  it('should create unique uuid-shaped ids without needing a secure context', () => {
    const first = newId();

    expect(first).toMatch(/^[0-9a-f]{8}-[0-9a-f]{4}-4[0-9a-f]{3}-[89ab][0-9a-f]{3}-[0-9a-f]{12}$/);
    expect(newId()).not.toBe(first);
  });

  it('should round-trip connector ids', () => {
    expect(parseSourceConnector(sourceConnectorId('abc'))).toEqual({ nodeId: 'abc', answer: null });
    expect(parseSourceConnector(sourceConnectorId('abc', 'a::b'))).toEqual({ nodeId: 'abc', answer: 'a::b' });
    expect(parseTargetConnector(targetConnectorId('abc'))).toBe('abc');
  });
});
