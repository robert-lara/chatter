import { HttpErrorResponse } from '@angular/common/http';
import { Component, OnInit, computed, inject, input, signal, viewChild } from '@angular/core';
import {
  FCanvasComponent,
  FCreateConnectionEvent,
  FDeleteSelectedEvent,
  FFlowComponent,
  FFlowModule,
  FSelectionChangeEvent,
  FZoomDirective,
  provideFFlow,
  withConnectionFlow,
} from '@foblex/flow';
import { EvaluatorKind } from '../models/evaluator-kind.model';
import { Flow } from '../models/flow.model';
import { NodeKind } from '../models/node-kind.model';
import { FlowsService } from '../services/flows.service';
import {
  addAnswer,
  addNode,
  changeEvaluator,
  changePromptText,
  connectNodes,
  isEditableKind,
  moveNode,
  parseSourceConnector,
  parseTargetConnector,
  removeAnswer,
  renameAnswer,
  removeEdges,
  removeNodes,
  sourceConnectorId,
  targetConnectorId,
} from '../utils/flow-graph.util';
import { autoArrange, hasOverlappingNodes } from '../utils/flow-layout.util';

const FIT_PADDING = { x: 80, y: 80 };
const MAXIMUM_FIT_SCALE = 1;
const RENDER_DELAY_MILLISECONDS = 60;

@Component({
  selector: 'app-flow-editor',
  imports: [FFlowModule, FZoomDirective],
  providers: [provideFFlow(withConnectionFlow('click'))],
  templateUrl: './flow-editor.component.html',
  styleUrl: './flow-editor.component.css',
})
export class FlowEditorComponent implements OnInit {
  private readonly flowsService = inject(FlowsService);

  readonly chatId = input.required<string>();

  protected readonly flow = signal<Flow>({ revision: 0, nodes: [], edges: [] });
  protected readonly selectedNodeIds = signal<string[]>([]);
  protected readonly selectedEdgeIds = signal<string[]>([]);
  protected readonly problems = signal<string[]>([]);
  protected readonly statusMessage = signal('');
  protected readonly isSaving = signal(false);
  protected readonly savedSnapshot = signal('');
  protected readonly isDirty = computed(() => JSON.stringify(this.flow()) !== this.savedSnapshot());
  protected readonly hasPromptNodes = computed(() => this.flow().nodes.some((node) => isEditableKind(node.kind)));

  protected readonly zoomPercent = signal(100);
  protected readonly isHelpOpen = signal(true);
  private readonly canvas = viewChild(FCanvasComponent);
  private readonly flowSurface = viewChild(FFlowComponent);
  private readonly zoom = viewChild(FZoomDirective);

  protected readonly sourceConnectorId = sourceConnectorId;
  protected readonly targetConnectorId = targetConnectorId;
  protected readonly isEditableKind = isEditableKind;

  ngOnInit(): void {
    this.flowsService.getFlow(this.chatId()).subscribe({
      next: (flow) => {
        this.savedSnapshot.set(JSON.stringify(flow));
        this.flow.set(hasOverlappingNodes(flow) ? autoArrange(flow) : flow);
        this.afterRender(() => this.redrawAndFit());
      },
      error: () => this.problems.set(['Could not load the flow.']),
    });
  }

  protected add(kind: NodeKind): void {
    this.flow.update((flow) => addNode(flow, kind));
    this.problems.set([]);
    this.statusMessage.set('Step added. Connect it into the chain, then save.');
    const added = this.flow().nodes[this.flow().nodes.length - 1];
    this.afterRender(() => this.canvas()?.centerGroupOrNode(added.id, true));
  }

  protected textLabel(kind: NodeKind): string {
    switch (kind) {
      case 'Condition':
        return 'What should be decided';
      case 'RunPrompt':
        return 'Instructions for the AI';
      default:
        return 'Text to add in front of the message';
    }
  }

  protected zoomIn(): void {
    this.zoom()?.zoomIn();
  }

  protected zoomOut(): void {
    this.zoom()?.zoomOut();
  }

  protected fitToScreen(): void {
    this.canvas()?.fitToScreen(FIT_PADDING, false, true, MAXIMUM_FIT_SCALE);
    this.afterRender(() => this.flowSurface()?.redraw());
  }

  protected resetZoom(): void {
    this.canvas()?.resetScaleAndCenter(true);
  }

  protected arrange(): void {
    this.flow.update((flow) => autoArrange(flow));
    this.statusMessage.set('Steps arranged top to bottom.');
    this.afterRender(() => this.redrawAndFit());
  }

  protected updateZoomLabel(): void {
    const scale = this.canvas()?.getScale() ?? 1;
    this.zoomPercent.set(Math.round(scale * 100));
  }

  protected zoomOnWheel(): boolean {
    return true;
  }

  private redrawAndFit(): void {
    this.flowSurface()?.redraw();
    this.afterRender(() => this.fitToScreen());
  }

  private afterRender(action: () => void): void {
    setTimeout(action, RENDER_DELAY_MILLISECONDS);
  }

  protected move(nodeId: string, position: { x: number; y: number }): void {
    this.flow.update((flow) => moveNode(flow, nodeId, position.x, position.y));
  }

  protected edit(nodeId: string, text: string): void {
    this.flow.update((flow) => changePromptText(flow, nodeId, text));
  }

  protected connect(event: FCreateConnectionEvent): void {
    if (!event.targetId) {
      return;
    }

    const source = parseSourceConnector(event.sourceId);
    const targetNodeId = parseTargetConnector(event.targetId);
    this.flow.update((flow) => connectNodes(flow, source.nodeId, targetNodeId, source.answer));
  }

  protected chooseEvaluator(nodeId: string, evaluator: string): void {
    this.flow.update((flow) => changeEvaluator(flow, nodeId, evaluator as EvaluatorKind));
  }

  protected addAnswerTo(nodeId: string): void {
    this.flow.update((flow) => addAnswer(flow, nodeId));
  }

  protected renameAnswerOf(nodeId: string, index: number, text: string): void {
    this.flow.update((flow) => renameAnswer(flow, nodeId, index, text));
  }

  protected removeAnswerOf(nodeId: string, index: number): void {
    this.flow.update((flow) => removeAnswer(flow, nodeId, index));
  }

  protected select(event: FSelectionChangeEvent): void {
    this.selectedNodeIds.set(event.nodeIds);
    this.selectedEdgeIds.set(event.connectionIds);
  }

  protected deleteSelected(event: FDeleteSelectedEvent): void {
    this.remove(event.nodeIds, event.connectionIds);
  }

  protected removeSelection(): void {
    this.remove(this.selectedNodeIds(), this.selectedEdgeIds());
  }

  protected removeNode(nodeId: string): void {
    this.remove([nodeId], []);
  }

  protected save(): void {
    this.isSaving.set(true);
    this.problems.set([]);
    this.statusMessage.set('');
    this.flowsService.saveFlow(this.chatId(), this.flow()).subscribe({
      next: (result) => {
        this.isSaving.set(false);
        this.statusMessage.set('Flow saved.');
        this.flow.update((flow) => ({ ...flow, revision: result.revision }));
        this.savedSnapshot.set(JSON.stringify(this.flow()));
      },
      error: (error: HttpErrorResponse) => {
        this.isSaving.set(false);
        this.problems.set(this.readProblems(error));
      },
    });
  }

  private remove(nodeIds: string[], edgeIds: string[]): void {
    this.flow.update((flow) => removeEdges(removeNodes(flow, nodeIds), edgeIds));
    this.selectedNodeIds.set([]);
    this.selectedEdgeIds.set([]);
    this.statusMessage.set('');
  }

  private readProblems(error: HttpErrorResponse): string[] {
    const errors = error.error?.errors as Record<string, string[]> | undefined;

    if (error.status === 400 && errors) {
      return Object.values(errors).flat();
    }

    if (error.status === 409 && error.error?.title) {
      return [error.error.title as string];
    }

    return ['Could not save the flow.'];
  }
}
