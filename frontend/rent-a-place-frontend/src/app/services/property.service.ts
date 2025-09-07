import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

export interface PropertyImage {
  id: number;
  filePath: string;
  isPrimary: boolean;
}

export interface Property {
  id: number;
  title: string;
  description: string;
  pricePerNight: number;
  location: string;
  propertyType: string;
  ownerId: number;
  ownerName: string;
  propertyImages: PropertyImage[];
}

export interface CreateProperty {
  title: string;
  description: string;
  pricePerNight: number;
  location: string;
  propertyType: string;
  images: File[];
}

@Injectable({
  providedIn: 'root'
})
export class PropertyService {
  private apiUrl = 'https://localhost:54743/api/propertiesapi';

  constructor(private http: HttpClient) { }

  getAll(): Observable<Property[]> {
    return this.http.get<Property[]>(this.apiUrl);
  }

  getById(id: number): Observable<Property> {
    return this.http.get<Property>(`${this.apiUrl}/${id}`);
  }

  create(formData: FormData): Observable<any> {
    return this.http.post(this.apiUrl, formData);
  }

  update(id: number, formData: FormData): Observable<any> {
    return this.http.put(`${this.apiUrl}/${id}`, formData);
  }

  delete(id: number): Observable<any> {
    return this.http.delete(`${this.apiUrl}/${id}`);
  }

  getImageUrl(filePath: string): string {
    return `https://localhost:54743${filePath}`;
  }
}
