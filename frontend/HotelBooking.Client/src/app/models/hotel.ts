export interface Hotel {
  hotelId: number;
  hotelName: string;
  description?: string;
  address: string;
  city: string;
  state: string;
  country: string;
  phoneNumber: string;
  email?: string;
  rating: number;
  createdAt: string;
}

export interface CreateHotel {
  hotelName: string;
  description?: string;
  address: string;
  city: string;
  state: string;
  country: string;
  phoneNumber: string;
  email?: string;
  rating: number;
}