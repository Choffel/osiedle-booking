import { Component } from '@angular/core';
import { RouterLink, RouterLinkActive } from '@angular/router';

@Component({
  imports: [RouterLink, RouterLinkActive],
  selector: 'app-admin-side-bar',
  styleUrl: './admin-side-bar.scss',
  templateUrl: './admin-side-bar.html',
})
export class AdminSideBar {}
