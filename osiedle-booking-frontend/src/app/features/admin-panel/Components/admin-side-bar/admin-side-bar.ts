import { Component } from '@angular/core';
import { RouterLink, RouterLinkActive } from '@angular/router';
import { BusinessSwitcherComponent } from '../../../business/components/business-switcher/business-switcher';

@Component({
  imports: [RouterLink, RouterLinkActive, BusinessSwitcherComponent],
  selector: 'app-admin-side-bar',
  styleUrl: './admin-side-bar.scss',
  templateUrl: './admin-side-bar.html',
})
export class AdminSideBar {}
