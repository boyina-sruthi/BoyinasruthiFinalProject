import { Component, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { ReservationService, Reservation } from '../../services/reservation.service';
import { AuthService } from '../../services/auth.service';
import { PropertyService } from '../../services/property.service';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-reservations',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './reservations.component.html',
  styleUrls: ['./reservations.component.css']
})
export class ReservationsComponent implements OnInit {
  reservations: Reservation[] = [];
  userRole: string | null = null;
  isLoggedIn = false;

  constructor(
    private reservationService: ReservationService,
    private authService: AuthService,
    private propertyService: PropertyService,
    private router: Router
  ) {}

  ngOnInit() {
    this.authService.isLoggedIn$.subscribe(isLoggedIn => {
      this.isLoggedIn = isLoggedIn;
      if (isLoggedIn) {
        this.userRole = this.authService.getUserRole();
        this.loadReservations();
      } else {
        this.userRole = null;
        this.reservations = [];
      }
    });
  }

  loadReservations() {
    if (this.userRole === 'Owner') {
      this.reservationService.getForOwner().subscribe({
        next: (data) => {
          this.reservations = data;
          // Sort reservations by id descending to show latest first
          this.reservations.sort((a, b) => b.id - a.id);
        },
        error: (error) => {
          console.error('Error loading reservations for owner', error);
        }
      });
    } else if (this.userRole === 'User') {
      this.reservationService.getForUser().subscribe({
        next: (data) => {
          this.reservations = data;
          // Sort reservations by id descending to show latest first
          this.reservations.sort((a, b) => b.id - a.id);
        },
        error: (error) => {
          console.error('Error loading reservations for user', error);
        }
      });
    }
  }

  confirmReservation(id: number) {
    this.reservationService.confirm(id).subscribe({
      next: () => this.loadReservations(),
      error: (error) => console.error('Error confirming reservation', error)
    });
  }

  cancelReservation(id: number) {
    if (this.userRole === 'Owner') {
      this.reservationService.updateStatus(id, 'Cancelled').subscribe({
        next: () => this.loadReservations(),
        error: (error) => console.error('Error cancelling reservation', error)
      });
    } else if (this.userRole === 'User') {
      this.reservationService.cancel(id).subscribe({
        next: () => this.loadReservations(),
        error: (error) => console.error('Error cancelling reservation', error)
      });
    }
  }

  setOnHold(id: number) {
    this.reservationService.updateStatus(id, 'On Hold').subscribe({
      next: () => this.loadReservations(),
      error: (error) => console.error('Error setting reservation on hold', error)
    });
  }

  getImageUrl(filePath: string): string {
    return this.propertyService.getImageUrl(filePath);
  }

  viewReservationDetails(id: number) {
    this.router.navigateByUrl(`/reservations/${id}`);
  }
}
