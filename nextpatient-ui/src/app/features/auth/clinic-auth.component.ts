import { Component, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { AuthService } from '../../core/services/auth.service';
import { LoginClinicRequest, RegisterClinicRequest } from '../../core/models/nextpatient.models';

@Component({
  selector: 'app-clinic-auth',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './clinic-auth.component.html',
  styleUrl: './clinic-auth.component.css'
})
export class ClinicAuthComponent {
  private readonly authService = inject(AuthService);
  private readonly router = inject(Router);

  readonly mode = signal<'login' | 'register'>('login');
  readonly loading = signal(false);
  readonly errorMessage = signal<string | null>(null);

  loginForm: LoginClinicRequest = {
    loginEmail: '',
    password: ''
  };

  registerForm: RegisterClinicRequest = {
    name: '',
    loginEmail: '',
    password: '',
    phone: '',
    address: ''
  };

  switchMode(nextMode: 'login' | 'register'): void {
    this.mode.set(nextMode);
    this.errorMessage.set(null);
  }

  submitLogin(): void {
    if (!this.loginForm.loginEmail || !this.loginForm.password) {
      this.errorMessage.set('Please enter both email and password.');
      return;
    }

    this.loading.set(true);
    this.errorMessage.set(null);

    this.authService.login(this.loginForm).subscribe({
      next: () => {
        this.loading.set(false);
        this.router.navigate(['/reception']);
      },
      error: (err) => {
        this.loading.set(false);
        this.errorMessage.set(err.error || 'Invalid email or password.');
      }
    });
  }

  submitRegister(): void {
    if (!this.registerForm.name || !this.registerForm.loginEmail || !this.registerForm.password) {
      this.errorMessage.set('Clinic name, login email, and password are required.');
      return;
    }

    this.loading.set(true);
    this.errorMessage.set(null);

    this.authService.register(this.registerForm).subscribe({
      next: () => {
        this.loading.set(false);
        this.router.navigate(['/reception']);
      },
      error: (err) => {
        this.loading.set(false);
        if (err.status === 409) {
          this.errorMessage.set('A clinic with this email is already registered. Please sign in instead.');
        } else {
          this.errorMessage.set(
            typeof err.error === 'string' ? err.error : 'Registration failed. Please check your details.'
          );
        }
      }
    });
  }
}