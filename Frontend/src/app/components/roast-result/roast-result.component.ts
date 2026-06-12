import { Component, Input } from '@angular/core';
import { MarkdownComponent } from 'ngx-markdown';

@Component({
  selector: 'app-roast-result',
  standalone: true,
  imports: [MarkdownComponent],
  templateUrl: './roast-result.component.html',
  styleUrl: './roast-result.component.scss'
})
export class RoastResultComponent {
  @Input() content = '';
  @Input() loading = false;
  @Input() error: string | null = null;

  copySuccess = false;

  copyToClipboard(): void {
    navigator.clipboard.writeText(this.content).then(() => {
      this.copySuccess = true;
      setTimeout(() => (this.copySuccess = false), 2000);
    });
  }
}
