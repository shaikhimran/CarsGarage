import { Component, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';
import { MatCardModule } from '@angular/material/card';
import { MatIconModule } from '@angular/material/icon';
import { MatButtonModule } from '@angular/material/button';
import { CustomerService } from '../../services/customer.service';
import { AuthService } from '../../services/auth.service';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [CommonModule, MatCardModule, MatIconModule, MatButtonModule],
  templateUrl: './dashboard.component.html',
  styleUrl: './dashboard.component.scss',
})
export class DashboardComponent implements OnInit {
  totalCustomers = signal(0);
  userName = signal('');

  cards = [
    {
      title: 'Total Customers',
      icon: 'people',
      color: '#1a237e',
      bgColor: '#e8eaf6',
    },
    {
      title: 'Vehicles Registered',
      icon: 'directions_car',
      color: '#00695c',
      bgColor: '#e0f2f1',
    },
    {
      title: 'Active Services',
      icon: 'build',
      color: '#e65100',
      bgColor: '#fff3e0',
    },
    {
      title: 'This Month',
      icon: 'calendar_today',
      color: '#4a148c',
      bgColor: '#f3e5f5',
    },
  ];

  constructor(
    private customerService: CustomerService,
    private authService: AuthService,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.userName.set(this.authService.user()?.username || 'User');
    this.customerService.getCustomers(1, 1).subscribe({
      next: (result) => this.totalCustomers.set(result.totalCount),
      error: () => this.totalCustomers.set(0),
    });
  }

  goToCustomers(): void {
    this.router.navigate(['/customers']);
  }
}
