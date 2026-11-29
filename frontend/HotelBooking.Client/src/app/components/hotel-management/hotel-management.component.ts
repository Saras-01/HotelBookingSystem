import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';

import { Hotel, CreateHotel } from '../../models/hotel';
import { HotelService } from '../../services/hotel.service';

@Component({
  selector: 'app-hotel-management',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './hotel-management.component.html',
  styleUrl: './hotel-management.component.css'
})
export class HotelManagementComponent implements OnInit {

  hotels: Hotel[] = [];

  hotel: CreateHotel = this.emptyHotel();

  editingId: number | null = null;

  message = '';

  constructor(private hotelService: HotelService) {}

  ngOnInit(): void {
    this.loadHotels();
  }

  emptyHotel(): CreateHotel {
    return {
      hotelName: '',
      description: '',
      address: '',
      city: '',
      state: '',
      country: '',
      phoneNumber: '',
      email: '',
      rating: 0
    };
  }

  loadHotels(): void {
    this.hotelService.getAllHotels().subscribe({
      next: (data) => {
        this.hotels = data;
      },
      error: () => {
        this.message = 'Unable to load hotels';
      }
    });
  }

  saveHotel(): void {

    if (this.editingId === null) {

      this.hotelService.createHotel(this.hotel).subscribe({
        next: () => {
          this.message = 'Hotel added successfully';
          this.resetForm();
          this.loadHotels();
        },
        error: () => {
          this.message = 'Failed to add hotel';
        }
      });

    } else {

      this.hotelService.updateHotel(
        this.editingId,
        this.hotel
      ).subscribe({
        next: () => {
          this.message = 'Hotel updated successfully';
          this.resetForm();
          this.loadHotels();
        },
        error: () => {
          this.message = 'Failed to update hotel';
        }
      });

    }
  }

  editHotel(hotel: Hotel): void {

    this.editingId = hotel.hotelId;

    this.hotel = {
      hotelName: hotel.hotelName,
      description: hotel.description,
      address: hotel.address,
      city: hotel.city,
      state: hotel.state,
      country: hotel.country,
      phoneNumber: hotel.phoneNumber,
      email: hotel.email,
      rating: hotel.rating
    };
  }

  deleteHotel(id: number): void {

    if (!confirm('Are you sure you want to delete this hotel?')) {
      return;
    }

    this.hotelService.deleteHotel(id).subscribe({
      next: () => {
        this.message = 'Hotel deleted successfully';
        this.loadHotels();
      },
      error: () => {
        this.message = 'Failed to delete hotel';
      }
    });
  }

  resetForm(): void {
    this.hotel = this.emptyHotel();
    this.editingId = null;
  }
}