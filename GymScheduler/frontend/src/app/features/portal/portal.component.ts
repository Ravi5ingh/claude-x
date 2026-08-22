import { Component, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute } from '@angular/router';
import { PortalService } from '../../core/services/portal.service';
import { PortalStatus } from '../../core/models';

@Component({
  selector: 'app-portal',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './portal.component.html',
})
export class PortalComponent implements OnInit {
  readonly status = signal<PortalStatus | null>(null);
  readonly notFound = signal(false);

  constructor(
    private readonly route: ActivatedRoute,
    private readonly portalService: PortalService
  ) {}

  ngOnInit(): void {
    const id = this.route.snapshot.paramMap.get('id')!;
    this.portalService.getStatus(id).subscribe({
      next: (s) => this.status.set(s),
      error: () => this.notFound.set(true),
    });
  }
}
