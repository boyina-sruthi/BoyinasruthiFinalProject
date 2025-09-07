import { Component, OnInit } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { ReservationService, Reservation } from '../../services/reservation.service';
import { PropertyService } from '../../services/property.service';
import { CommonModule, DatePipe } from '@angular/common';

@Component({
  selector: 'app-reservation-details',
  standalone: true,
  imports: [CommonModule, DatePipe],
  templateUrl: './reservation-details.component.html',
  styleUrls: ['./reservation-details.component.css']
})
export class ReservationDetailsComponent implements OnInit {
  reservation: Reservation | null = null;
  loading: boolean = true;
  error: string | null = null;

  constructor(
    private route: ActivatedRoute,
    private reservationService: ReservationService,
    private propertyService: PropertyService,
    private router: Router
  ) {}

  ngOnInit() {
    const reservationId = Number(this.route.snapshot.paramMap.get('id'));
    if (!reservationId) {
      this.error = 'Invalid reservation ID';
      this.loading = false;
      return;
    }
    this.reservationService.getById(reservationId).subscribe({
      next: (res) => {
        this.reservation = res;
        this.loading = false;
      },
      error: (err) => {
        this.error = 'Failed to load reservation details';
        this.loading = false;
      }
    });
  }

  cancelReservation() {
    if (!this.reservation) return;
    this.reservationService.cancel(this.reservation.id).subscribe({
      next: () => {
        alert('Reservation cancelled successfully');
        this.router.navigate(['/reservations']);
      },
      error: (err) => {
        alert('Failed to cancel reservation');
      }
    });
  }

  getImageUrl(filePath: string): string {
    return this.propertyService.getImageUrl(filePath);
  }
}
