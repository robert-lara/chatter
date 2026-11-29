import { FlowEdge } from './flow-edge.model';
import { FlowNode } from './flow-node.model';

export interface Flow {
  revision: number;
  nodes: FlowNode[];
  edges: FlowEdge[];
}
