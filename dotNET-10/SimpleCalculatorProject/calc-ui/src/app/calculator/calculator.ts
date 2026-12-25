import {
    Component,
    inject,
    signal
} from '@angular/core';

import {
    FormsModule
} from '@angular/forms';

import {
    HttpErrorResponse
} from '@angular/common/http';

import {
    CalculatorService
} from '../services/calculator.service';

import {
    CalculationErrorResponse
} from '../models/calculator.model';

@Component({
    selector: 'app-calculator',
    standalone: true,
    imports: [FormsModule],
    templateUrl: './calculator.html',
    styleUrl: './calculator.css'
})
export class Calculator {

    private readonly calculatorService =
        inject(CalculatorService);

    // Input values
    firstVal: number | null = null;

    secondVal: number | null = null;

    // Available operations
    readonly operations = [
        { icon: '+', name: 'Add' },
        { icon: '-', name: 'Subtract' },
        { icon: '×', name: 'Multiply' },
        { icon: '÷', name: 'Divide' }
    ];

    // Signals
    readonly selectedOperation = signal<string>('+');

    readonly result = signal<string>('');

    readonly errorMessage = signal<string>('');

    readonly isLoading = signal<boolean>(false);

    readonly calculationId = signal<string>('');

    // Select arithmetic operation
    selectOperation(operation: string): void {

        if (this.isLoading()) {
            return;
        }

        this.selectedOperation.set(operation);

        this.result.set('');

        this.errorMessage.set('');

        this.calculationId.set('');
    }

    // Calculate using backend API
    calculate(): void {

        if (this.isLoading()) {
            return;
        }

        // Validate first number
        if (
            this.firstVal === null ||
            !Number.isSafeInteger(this.firstVal)
        ) {
            this.errorMessage.set(
                'Please enter a valid first integer.'
            );

            this.result.set('');
            return;
        }

        // Validate second number
        if (
            this.secondVal === null ||
            !Number.isSafeInteger(this.secondVal)
        ) {
            this.errorMessage.set(
                'Please enter a valid second integer.'
            );

            this.result.set('');
            return;
        }

        // Reset previous output
        this.errorMessage.set('');

        this.result.set('');

        this.calculationId.set('');

        this.isLoading.set(true);

        // Call ASP.NET Core API
        this.calculatorService.calculate({
            firstVal: this.firstVal,
            secondVal: this.secondVal,
            operationIcon: this.selectedOperation()
        }).subscribe({

            next: (response) => {

                this.calculationId.set(
                    response.calculationID
                );

                if (response.exception !== null) {

                    this.errorMessage.set(
                        'Calculation failed. Check the input values.'
                    );

                } else if (response.result !== null) {

                    this.result.set(
                        String(response.result)
                    );

                } else {

                    this.errorMessage.set(
                        'No calculation result was returned.'
                    );
                }

                this.isLoading.set(false);
            },

            error: (error: HttpErrorResponse) => {

                if (error.status === 400) {

                    const response =
                        error.error as CalculationErrorResponse;

                    if (response?.calculationID) {
                        this.calculationId.set(
                            response.calculationID
                        );
                    }

                    this.errorMessage.set(
                        response?.error ??
                        'Calculation failed. Check the input values.'
                    );

                } else if (error.status === 0) {

                    this.errorMessage.set(
                        'Unable to connect to the backend API.'
                    );

                } else {

                    this.errorMessage.set(
                        'An unexpected server error occurred.'
                    );
                }

                this.isLoading.set(false);
            }
        });
    }

    // Clear calculator
    clear(): void {

        if (this.isLoading()) {
            return;
        }

        this.firstVal = null;

        this.secondVal = null;

        this.selectedOperation.set('+');

        this.result.set('');

        this.errorMessage.set('');

        this.calculationId.set('');
    }
}