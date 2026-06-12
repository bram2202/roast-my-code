import { Component } from '@angular/core';
import { CodeEditorComponent } from './components/code-editor/code-editor.component';
import { RoastResultComponent } from './components/roast-result/roast-result.component';
import { RoastService } from './services/roast.service';
import { RoastRequest } from './models/roast-request';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [CodeEditorComponent, RoastResultComponent],
  templateUrl: './app.component.html',
  styleUrl: './app.component.scss'
})
export class AppComponent {
  resultContent = '';
  loading = false;
  error: string | null = null;

  constructor(private readonly roastService: RoastService) {}

  onRoastRequested(request: RoastRequest): void {
    this.loading = true;
    this.error = null;
    this.resultContent = '';

    this.roastService.roast(request).subscribe({
      next: (response) => {
        this.resultContent = response.content;
        this.loading = false;
      },
      error: (err) => {
        this.loading = false;
        if (err.status === 502) {
          this.error = 'Could not reach the AI backend. Is Ollama running on your Mac Mini?';
        } else if (err.status === 400) {
          this.error = 'Invalid request. Please paste some code first.';
        } else {
          this.error = 'Something went wrong. Check the console for details.';
        }
        console.error('Roast error:', err);
      }
    });
  }
}

