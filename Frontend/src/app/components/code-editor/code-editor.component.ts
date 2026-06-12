import { Component, EventEmitter, Output } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RoastRequest } from '../../models/roast-request';

const LANGUAGES = [
  { value: '', label: 'Auto-detect' },
  { value: 'csharp', label: 'C#' },
  { value: 'typescript', label: 'TypeScript' },
  { value: 'javascript', label: 'JavaScript' },
  { value: 'python', label: 'Python' },
  { value: 'java', label: 'Java' },
  { value: 'cpp', label: 'C++' },
  { value: 'go', label: 'Go' },
  { value: 'rust', label: 'Rust' },
  { value: 'php', label: 'PHP' },
  { value: 'sql', label: 'SQL' },
];

@Component({
  selector: 'app-code-editor',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './code-editor.component.html',
  styleUrl: './code-editor.component.scss'
})
export class CodeEditorComponent {
  @Output() roastRequested = new EventEmitter<RoastRequest>();

  code = '';
  language = '';
  readonly languages = LANGUAGES;

  submit(): void {
    if (!this.code.trim()) return;
    this.roastRequested.emit({
      code: this.code,
      language: this.language || undefined
    });
  }
}
