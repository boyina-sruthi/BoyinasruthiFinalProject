import { Component, OnInit } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { PropertyService, Property } from '../../services/property.service';
import { ReservationService, Reservation, CreateReservation } from '../../services/reservation.service';
import { AuthService } from '../../services/auth.service';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-property-details',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './property-details.component.html',
  styleUrls: ['./property-details.component.css']
})
export class PropertyDetailsComponent implements OnInit {
  property: Property | null = null;
  reservations: Reservation[] = [];
  userRole: string | null = null;
  isOwner: boolean = false;
  startDate: string = '';
  endDate: string = '';

  constructor(
    private route: ActivatedRoute,
    private router: Router,
    private propertyService: PropertyService,
    private reservationService: ReservationService,
    private authService: AuthService
  ) {}

  ngOnInit() {
    this.userRole = this.authService.getUserRole();
    const propertyId = Number(this.route.snapshot.paramMap.get('id'));
    this.loadProperty(propertyId);
    this.loadReservations(propertyId);
  }

  loadProperty(id: number) {
    this.propertyService.getById(id).subscribe({
      next: (data) => {
        this.property = data;
        this.isOwner = this.userRole === 'Owner' && this.property?.ownerId === this.authService.getUserId();
      },
      error: (error) => {
        console.error('Error loading property details', error);
      }
    });
  }

  reserveProperty() {
    if (!this.property) {
      return;
    }
    const reservation: CreateReservation = {
      propertyId: this.property.id,
      startDate: this.startDate,
      endDate: this.endDate
    };
    this.reservationService.create(reservation).subscribe({
      next: (res) => {
        console.log('Reservation response:', res);
        alert('Reservation successful!');
        this.startDate = '';
        this.endDate = '';
        // Navigate to Manage My Reservations page after successful reservation
        setTimeout(() => {
          this.router.navigateByUrl('/reservations');
        }, 100);
      },
      error: (error: any) => {
        console.error('Error creating reservation', error);
        alert('Failed to create reservation.');
      }
    });
  }

  loadReservations(propertyId: number) {
    if (this.isOwner) {
      this.reservationService.getByPropertyId(propertyId).subscribe({
        next: (data: Reservation[]) => {
          this.reservations = data;
        },
        error: (error: any) => {
          console.error('Error loading reservations', error);
        }
      });
    }
  }
}
