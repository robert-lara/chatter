import { FlowNode } from '../models/flow-node.model';
import { Flow } from '../models/flow.model';

const HORIZONTAL_GAP = 90;
const VERTICAL_GAP = 120;
const MARGIN = 80;
const OVERLAP_WIDTH = 240;
const OVERLAP_HEIGHT = 90;

export function nodeWidth(node: FlowNode): number {
  return node.kind === 'Condition' ? 290 : 250;
}

export function estimateNodeHeight(node: FlowNode): number {
  switch (node.kind) {
    case 'Input':
    case 'Output':
      return 80;
    case 'Condition':
      return 280 + node.answers.length * 44;
    default:
      return 190;
  }
}

export function hasOverlappingNodes(flow: Flow): boolean {
  const nodes = flow.nodes;

  for (let first = 0; first < nodes.length; first++) {
    for (let second = first + 1; second < nodes.length; second++) {
      const closeHorizontally = Math.abs(nodes[first].x - nodes[second].x) < OVERLAP_WIDTH;
      const closeVertically = Math.abs(nodes[first].y - nodes[second].y) < OVERLAP_HEIGHT;

      if (closeHorizontally && closeVertically) {
        return true;
      }
    }
  }

  return false;
}

export function autoArrange(flow: Flow): Flow {
  const depths = calculateDepths(flow);
  const layers = groupIntoLayers(flow.nodes, depths);
  const centers = new Map<string, number>();
  const positions = new Map<string, { x: number; y: number }>();
  let top = MARGIN;

  for (const layer of layers) {
    const ordered = orderByParents(layer, flow, centers);
    const totalWidth =
      ordered.reduce((sum, node) => sum + nodeWidth(node), 0) + HORIZONTAL_GAP * (ordered.length - 1);
    let left = -totalWidth / 2;

    for (const node of ordered) {
      positions.set(node.id, { x: left, y: top });
      centers.set(node.id, left + nodeWidth(node) / 2);
      left += nodeWidth(node) + HORIZONTAL_GAP;
    }

    top += Math.max(...ordered.map(estimateNodeHeight)) + VERTICAL_GAP;
  }

  const leftmost = Math.min(...[...positions.values()].map((position) => position.x));

  return {
    ...flow,
    nodes: flow.nodes.map((node) => {
      const position = positions.get(node.id);
      return position ? { ...node, x: position.x - leftmost + MARGIN, y: position.y } : node;
    }),
  };
}

function calculateDepths(flow: Flow): Map<string, number> {
  const depths = new Map<string, number>(flow.nodes.map((node) => [node.id, 0]));

  for (let pass = 0; pass < flow.nodes.length; pass++) {
    for (const edge of flow.edges) {
      const next = (depths.get(edge.sourceNodeId) ?? 0) + 1;

      if (next > (depths.get(edge.targetNodeId) ?? 0) && next <= flow.nodes.length) {
        depths.set(edge.targetNodeId, next);
      }
    }
  }

  return depths;
}

function groupIntoLayers(nodes: FlowNode[], depths: Map<string, number>): FlowNode[][] {
  const layers: FlowNode[][] = [];

  for (const node of nodes) {
    const depth = depths.get(node.id) ?? 0;
    (layers[depth] ??= []).push(node);
  }

  return layers.filter((layer) => layer !== undefined);
}

function orderByParents(layer: FlowNode[], flow: Flow, centers: Map<string, number>): FlowNode[] {
  const average = (node: FlowNode): number => {
    const parents = flow.edges
      .filter((edge) => edge.targetNodeId === node.id)
      .map((edge) => centers.get(edge.sourceNodeId))
      .filter((center): center is number => center !== undefined);

    return parents.length === 0 ? 0 : parents.reduce((sum, center) => sum + center, 0) / parents.length;
  };

  return [...layer].sort((first, second) => average(first) - average(second));
}
