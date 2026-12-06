import { Component } from '@angular/core';
import { AdminSideBar } from '../../Components/admin-side-bar/admin-side-bar';
import { AvaibleSlotsPanel } from '../../Components/avaible-slots-panel/avaible-slots-panel';

@Component({
  imports: [AdminSideBar, AvaibleSlotsPanel],
  selector: 'app-admin-panel-page',
  styleUrl: './admin-panel-page.scss',
  templateUrl: './admin-panel-page.html',
})
export class AdminPanelPageComponent {}
