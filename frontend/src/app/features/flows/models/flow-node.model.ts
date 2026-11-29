import { EvaluatorKind } from './evaluator-kind.model';
import { NodeKind } from './node-kind.model';

export interface FlowNode {
  id: string;
  kind: NodeKind;
  promptText: string;
  x: number;
  y: number;
  answers: string[];
  evaluator: EvaluatorKind;
}
