import { Component, input } from '@angular/core';
import { RouterLink } from '@angular/router';
import { FlowEditorComponent } from '../components/flow-editor.component';

@Component({
  selector: 'app-flow-page',
  imports: [RouterLink, FlowEditorComponent],
  templateUrl: './flow-page.component.html',
  styleUrl: './flow-page.component.css',
})
export class FlowPageComponent {
  readonly chatId = input.required<string>();
}
