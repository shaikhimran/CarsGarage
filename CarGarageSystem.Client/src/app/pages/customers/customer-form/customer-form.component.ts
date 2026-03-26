import { Component, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, Router } from '@angular/router';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatSelectModule } from '@angular/material/select';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { MatDividerModule } from '@angular/material/divider';
import { CustomerService } from '../../../services/customer.service';

@Component({
  selector: 'app-customer-form',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    MatCardModule,
    MatFormFieldModule,
    MatInputModule,
    MatButtonModule,
    MatIconModule,
    MatSelectModule,
    MatProgressSpinnerModule,
    MatSnackBarModule,
    MatDividerModule,
  ],
  templateUrl: './customer-form.component.html',
  styleUrl: './customer-form.component.scss',
})
export class CustomerFormComponent implements OnInit {
  customerForm!: FormGroup;
  isEditMode = signal(false);
  loading = signal(false);
  saving = signal(false);
  customerId: number | null = null;

  currentYear = new Date().getFullYear();
  years: number[] = [];

  popularMakes = [
    'Toyota', 'Honda', 'Ford', 'Chevrolet', 'BMW', 'Mercedes-Benz',
    'Audi', 'Volkswagen', 'Nissan', 'Hyundai', 'Kia', 'Mazda',
    'Subaru', 'Lexus', 'Jeep', 'Ram', 'GMC', 'Dodge', 'Porsche',
    'Volvo', 'Land Rover', 'Jaguar', 'Tesla', 'Fiat', 'Alfa Romeo',
    'Mitsubishi', 'Suzuki', 'Peugeot', 'Renault', 'Skoda', 'SEAT',
    'Tata', 'Mahindra', 'Maruti Suzuki', 'Other',
  ];

  constructor(
    private fb: FormBuilder,
    private customerService: CustomerService,
    private route: ActivatedRoute,
    private router: Router,
    private snackBar: MatSnackBar
  ) {
    for (let y = this.currentYear + 1; y >= 1990; y--) {
      this.years.push(y);
    }
  }

  ngOnInit(): void {
    this.initForm();

    const id = this.route.snapshot.paramMap.get('id');
    if (id) {
      this.customerId = +id;
      this.isEditMode.set(true);
      this.loadCustomer();
    }
  }

  private initForm(): void {
    this.customerForm = this.fb.group({
      firstName: ['', [Validators.required, Validators.minLength(2), Validators.maxLength(50)]],
      lastName: ['', [Validators.required, Validators.minLength(2), Validators.maxLength(50)]],
      email: ['', [Validators.required, Validators.email]],
      phone: ['', [Validators.required, Validators.pattern(/^[\d\s\-\+\(\)]{7,15}$/)]],
      address: ['', [Validators.required, Validators.maxLength(200)]],
      vehicleRegistration: ['', [Validators.required, Validators.maxLength(20)]],
      carMake: ['', [Validators.required]],
      carModel: ['', [Validators.required, Validators.maxLength(50)]],
      carYear: [this.currentYear, [Validators.required, Validators.min(1900), Validators.max(this.currentYear + 1)]],
    });
  }

  private loadCustomer(): void {
    this.loading.set(true);
    this.customerService.getCustomer(this.customerId!).subscribe({
      next: (customer) => {
        this.customerForm.patchValue(customer);
        this.loading.set(false);
      },
      error: () => {
        this.snackBar.open('Failed to load customer', 'Close', { duration: 3000 });
        this.loading.set(false);
        this.router.navigate(['/customers']);
      },
    });
  }

  onSubmit(): void {
    if (this.customerForm.invalid) {
      this.customerForm.markAllAsTouched();
      return;
    }

    this.saving.set(true);
    const formValue = this.customerForm.value;

    if (this.isEditMode()) {
      this.customerService
        .updateCustomer({ ...formValue, id: this.customerId })
        .subscribe({
          next: () => {
            this.saving.set(false);
            this.snackBar.open('Customer updated successfully', 'Close', { duration: 3000 });
            this.router.navigate(['/customers']);
          },
          error: () => {
            this.saving.set(false);
            this.snackBar.open('Failed to update customer', 'Close', { duration: 3000 });
          },
        });
    } else {
      this.customerService.createCustomer(formValue).subscribe({
        next: () => {
          this.saving.set(false);
          this.snackBar.open('Customer created successfully', 'Close', { duration: 3000 });
          this.router.navigate(['/customers']);
        },
        error: () => {
          this.saving.set(false);
          this.snackBar.open('Failed to create customer', 'Close', { duration: 3000 });
        },
      });
    }
  }

  cancel(): void {
    this.router.navigate(['/customers']);
  }

  getErrorMessage(controlName: string): string {
    const control = this.customerForm.get(controlName);
    if (!control?.errors || !control.touched) return '';

    if (control.errors['required']) return 'This field is required';
    if (control.errors['email']) return 'Please enter a valid email';
    if (control.errors['minlength']) return `Minimum ${control.errors['minlength'].requiredLength} characters`;
    if (control.errors['maxlength']) return `Maximum ${control.errors['maxlength'].requiredLength} characters`;
    if (control.errors['pattern']) return 'Invalid format';
    if (control.errors['min']) return `Minimum value is ${control.errors['min'].min}`;
    if (control.errors['max']) return `Maximum value is ${control.errors['max'].max}`;

    return 'Invalid value';
  }
}
