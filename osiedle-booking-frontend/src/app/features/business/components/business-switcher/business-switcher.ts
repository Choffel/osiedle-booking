import { Component, inject } from '@angular/core';
import { BusinessContextService } from '../../services/business-context.service';

@Component({
  selector: 'app-business-switcher',
  styleUrl: './business-switcher.scss',
  templateUrl: './business-switcher.html',
})
export class BusinessSwitcherComponent {
  private readonly businessContextService = inject(BusinessContextService);

  readonly businesses = this.businessContextService.businesses;
  readonly activeBusiness = this.businessContextService.activeBusiness;
  readonly activeBusinessId = this.businessContextService.activeBusinessId;

  onBusinessChange(event: Event): void {
    if (!(event.target instanceof HTMLSelectElement)) {
      return;
    }

    this.businessContextService.selectBusiness(event.target.value);
  }
}
