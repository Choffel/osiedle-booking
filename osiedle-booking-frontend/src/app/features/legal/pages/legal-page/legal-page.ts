import { Component, inject } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';

type LegalDocument = 'terms' | 'privacy';

@Component({
  selector: 'app-legal-page',
  standalone: true,
  imports: [RouterLink],
  templateUrl: './legal-page.html',
  styleUrl: './legal-page.scss',
})
export class LegalPageComponent {
  private readonly route = inject(ActivatedRoute);

  private readonly document = this.route.snapshot.data['document'] as LegalDocument;

  readonly title =
    this.document === 'privacy'
      ? 'Polityka prywatności serwisu Barberio'
      : 'Regulamin dla klientów serwisu Barberio';
}
