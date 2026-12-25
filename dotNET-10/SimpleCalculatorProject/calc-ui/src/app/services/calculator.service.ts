import { inject, Injectable } from '@angular/core';

import {
  HttpClient
} from '@angular/common/http';

import {
  Observable
} from 'rxjs';

import {
  CalculationRequest,
  CalculationResponse
} from '../models/calculator.model';

@Injectable({
  providedIn: 'root'
})
export class CalculatorService {

  private readonly http = inject(HttpClient);

  private readonly apiUrl =
    'https://localhost:7295/api/calculator';

  calculate(
    request: CalculationRequest
  ): Observable<CalculationResponse> {

    return this.http.post<CalculationResponse>(
      `${this.apiUrl}/calculate`,
      request
    );
  }
}