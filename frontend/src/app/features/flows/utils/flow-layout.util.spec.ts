import { Flow } from '../models/flow.model';
import { autoArrange, hasOverlappingNodes } from './flow-layout.util';

describe('flow-layout util', () => {
  const stacked = (): Flow => ({
    revision: 0,
    nodes: [
      { id: 'in', kind: 'Input', promptText: '', x: 0, y: 0, answers: [], evaluator: 'Anthropic' },
      { id: 'c', kind: 'Condition', promptText: 'Q', x: 0, y: 0, answers: ['a', 'b'], evaluator: 'Anthropic' },
      { id: 'a', kind: 'AddPrompt', promptText: 'A', x: 0, y: 0, answers: [], evaluator: 'Anthropic' },
      { id: 'b', kind: 'AddPrompt', promptText: 'B', x: 0, y: 0, answers: [], evaluator: 'Anthropic' },
      { id: 'out', kind: 'Output', promptText: '', x: 0, y: 0, answers: [], evaluator: 'Anthropic' },
    ],
    edges: [
      { id: 'e1', sourceNodeId: 'in', targetNodeId: 'c', answer: null },
      { id: 'e2', sourceNodeId: 'c', targetNodeId: 'a', answer: 'a' },
      { id: 'e3', sourceNodeId: 'c', targetNodeId: 'b', answer: 'b' },
      { id: 'e4', sourceNodeId: 'a', targetNodeId: 'out', answer: null },
      { id: 'e5', sourceNodeId: 'b', targetNodeId: 'out', answer: null },
    ],
  });

  const find = (flow: Flow, id: string) => flow.nodes.find((node) => node.id === id)!;

  it('should detect nodes stacked on top of each other', () => {
    expect(hasOverlappingNodes(stacked())).toBe(true);
  });

  it('should leave no overlapping nodes after arranging', () => {
    expect(hasOverlappingNodes(autoArrange(stacked()))).toBe(false);
  });

  it('should place each step below the one before it', () => {
    const arranged = autoArrange(stacked());

    expect(find(arranged, 'c').y).toBeGreaterThan(find(arranged, 'in').y);
    expect(find(arranged, 'a').y).toBeGreaterThan(find(arranged, 'c').y);
    expect(find(arranged, 'out').y).toBeGreaterThan(find(arranged, 'a').y);
  });

  it('should put the branches of a condition side by side on the same row', () => {
    const arranged = autoArrange(stacked());

    expect(find(arranged, 'a').y).toBe(find(arranged, 'b').y);
    expect(find(arranged, 'a').x).not.toBe(find(arranged, 'b').x);
  });

  it('should keep every node at a positive position', () => {
    const arranged = autoArrange(stacked());

    expect(arranged.nodes.every((node) => node.x > 0 && node.y > 0)).toBe(true);
  });

  it('should not move nodes that are already spread out', () => {
    const spread: Flow = {
      revision: 0,
      nodes: [
        { id: 'in', kind: 'Input', promptText: '', x: 100, y: 80, answers: [], evaluator: 'Anthropic' },
        { id: 'out', kind: 'Output', promptText: '', x: 100, y: 320, answers: [], evaluator: 'Anthropic' },
      ],
      edges: [],
    };

    expect(hasOverlappingNodes(spread)).toBe(false);
  });
});
