import { Component, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { PropertyService, Property } from '../../services/property.service';
import { AuthService } from '../../services/auth.service';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, FormGroup, Validators } from '@angular/forms';

@Component({
  selector: 'app-properties',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './properties.component.html',
  styleUrls: ['./properties.component.css']
})
export class PropertiesComponent implements OnInit {
  properties: Property[] = [];
  userRole: string | null = null;
  isLoggedIn = false;
  updateForm: FormGroup;
  createForm: FormGroup;
  selectedProperty: Property | null = null;
  showUpdateForm = false;
  showCreateForm = false;
  selectedFiles: File[] = [];
  createFiles: File[] = [];

  constructor(
    private propertyService: PropertyService,
    private authService: AuthService,
    private fb: FormBuilder,
    private router: Router
  ) {
    this.updateForm = this.fb.group({
      title: ['', Validators.required],
      description: ['', Validators.required],
      pricePerNight: [0, Validators.required],
      location: ['', Validators.required],
      propertyType: ['', Validators.required]
    });

    this.createForm = this.fb.group({
      title: ['', Validators.required],
      description: ['', Validators.required],
      pricePerNight: [0, Validators.required],
      location: ['', Validators.required],
      propertyType: ['', Validators.required]
    });
  }

  ngOnInit() {
    this.loadProperties();
    this.authService.isLoggedIn$.subscribe(isLoggedIn => {
      this.isLoggedIn = isLoggedIn;
      if (isLoggedIn) {
        this.userRole = this.authService.getUserRole();
      } else {
        this.userRole = null;
      }
    });
  }

  loadProperties() {
    this.propertyService.getAll().subscribe({
      next: (data) => {
        this.properties = data;
      },
      error: (error) => {
        console.error('Error loading properties', error);
      }
    });
  }

  getImageUrl(property: Property): string {
    const primaryImage = property.propertyImages.find(img => img.isPrimary);
    if (primaryImage) {
      return this.propertyService.getImageUrl(primaryImage.filePath);
    }
    return '/assets/placeholder.jpg'; // fallback
  }

  isOwner(property: Property): boolean {
    // Assuming we have userId in authService
    // For now, assume owner if role is Owner
    return this.userRole === 'Owner' && property.ownerId === this.authService.getUserId();
  }

  createProperty() {
    this.showCreateForm = true;
  }

  onCreateFileSelected(event: any) {
    this.createFiles = Array.from(event.target.files);
  }

  submitCreateProperty() {
    if (this.createForm.valid) {
      const formData = new FormData();
      formData.append('Title', this.createForm.value.title);
      formData.append('Description', this.createForm.value.description);
      formData.append('PricePerNight', this.createForm.value.pricePerNight.toString());
      formData.append('Location', this.createForm.value.location);
      formData.append('PropertyType', this.createForm.value.propertyType);

      this.createFiles.forEach(file => {
        formData.append('Images', file);
      });

      this.propertyService.create(formData).subscribe({
        next: () => {
          this.loadProperties();
          this.showCreateForm = false;
          this.createForm.reset();
          this.createFiles = [];
        },
        error: (error) => {
          console.error('Error creating property', error);
        }
      });
    }
  }

  cancelCreate() {
    this.showCreateForm = false;
    this.createForm.reset();
    this.createFiles = [];
  }

  editProperty(property: Property) {
    this.selectedProperty = property;
    this.updateForm.patchValue({
      title: property.title,
      description: property.description,
      pricePerNight: property.pricePerNight,
      location: property.location,
      propertyType: property.propertyType
    });
    this.showUpdateForm = true;
  }

  viewDetails(property: Property) {
    // Navigate to property details page
    this.router.navigate(['/properties', property.id]);
  }

  onFileSelected(event: any) {
    this.selectedFiles = Array.from(event.target.files);
  }

  updateProperty() {
    if (this.selectedProperty && this.updateForm.valid) {
      const formData = new FormData();
      formData.append('Title', this.updateForm.value.title);
      formData.append('Description', this.updateForm.value.description);
      formData.append('PricePerNight', this.updateForm.value.pricePerNight.toString());
      formData.append('Location', this.updateForm.value.location);
      formData.append('PropertyType', this.updateForm.value.propertyType);

      this.selectedFiles.forEach(file => {
        formData.append('NewImages', file);
      });

      this.propertyService.update(this.selectedProperty.id, formData).subscribe({
        next: () => {
          this.loadProperties();
          this.showUpdateForm = false;
          this.selectedProperty = null;
          this.selectedFiles = [];
        },
        error: (error) => {
          console.error('Error updating property', error);
        }
      });
    }
  }

  deleteProperty(property: Property) {
    if (confirm('Are you sure you want to delete this property?')) {
      this.propertyService.delete(property.id).subscribe({
        next: () => {
          this.loadProperties();
        },
        error: (error) => {
          console.error('Error deleting property', error);
        }
      });
    }
  }

  cancelUpdate() {
    this.showUpdateForm = false;
    this.selectedProperty = null;
    this.selectedFiles = [];
  }
}
