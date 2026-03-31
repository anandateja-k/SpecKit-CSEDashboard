import { Component, Input } from '@angular/core';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-stat-card',
  standalone: true,
  imports: [CommonModule],
  template: `
    <div class="stat-card" [class]="'stat-card--' + color">
      <div class="stat-card__icon">
        <span class="material-icons-outlined">{{ icon }}</span>
      </div>
      <div class="stat-card__content">
        <span class="stat-card__value">{{ value }}</span>
        <span class="stat-card__label">{{ label }}</span>
      </div>
      <div class="stat-card__trend" *ngIf="trend">
        <span class="material-icons" [class.up]="trendDirection === 'up'" [class.down]="trendDirection === 'down'">
          {{ trendDirection === 'up' ? 'trending_up' : 'trending_down' }}
        </span>
        <span class="trend-value">{{ trend }}</span>
      </div>
    </div>
  `,
  styleUrl: './stat-card.component.scss'
})
export class StatCardComponent {
  @Input() icon = 'info';
  @Input() value: string | number = 0;
  @Input() label = '';
  @Input() color: 'plum' | 'teal' | 'sunset' | 'goldenrod' | 'success' | 'danger' = 'plum';
  @Input() trend?: string;
  @Input() trendDirection: 'up' | 'down' = 'up';
}
