import { Component } from '@angular/core';
import { HotelManagementComponent } from './components/hotel-management/hotel-management.component';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [HotelManagementComponent],
  template: '<app-hotel-management></app-hotel-management>'
})
export class AppComponent {}