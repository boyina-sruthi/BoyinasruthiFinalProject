import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { map } from 'rxjs/operators';
import { PropertyImage } from './property.service';

export interface Reservation {
  id: number;
  propertyId: number;
  propertyTitle: string;
  userId: number;
  userName: string;
  startDate: string;
  endDate: string;
  status: string;
  propertyImages: PropertyImage[];
}

export interface CreateReservation {
  propertyId: number;
  startDate: string;
  endDate: string;
}

@Injectable({
  providedIn: 'root'
})
export class ReservationService {
  private apiUrl = 'https://localhost:54743/api/reservationsapi';

  constructor(private http: HttpClient) { }

  create(reservation: CreateReservation): Observable<any> {
    return this.http.post(this.apiUrl, reservation);
  }

  getById(id: number): Observable<Reservation> {
    return this.http.get<Reservation>(`${this.apiUrl}/${id}`);
  }

  getForUser(): Observable<Reservation[]> {
    return this.http.get<Reservation[]>(`${this.apiUrl}/user/me`);
  }

  getForOwner(): Observable<Reservation[]> {
    return this.http.get<Reservation[]>(`${this.apiUrl}/owner/me`);
  }

  confirm(id: number): Observable<any> {
    return this.http.post(`${this.apiUrl}/${id}/confirm`, {});
  }

  updateStatus(id: number, status: string): Observable<any> {
    return this.http.post(`${this.apiUrl}/${id}/status`, JSON.stringify(status), {
      headers: { 'Content-Type': 'application/json' }
    });
  }

  cancel(id: number): Observable<any> {
    return this.http.post(`${this.apiUrl}/${id}/cancel`, {});
  }

  getByPropertyId(propertyId: number): Observable<Reservation[]> {
    // This will be used by owners to get reservations for their property
    return this.http.get<Reservation[]>(`${this.apiUrl}/owner/me`).pipe(
      map(reservations => reservations.filter(r => r.propertyId === propertyId))
    );
  }
}
