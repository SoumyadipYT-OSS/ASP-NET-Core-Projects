export interface CalculationRequest {
  firstVal: number;
  secondVal: number;
  operationIcon: string;
}

export interface CalculationResponse {
  calculationID: string;
  result: number | null;
  exception: string | null;
}

export interface CalculationErrorResponse {
  calculationID?: string;
  result?: number | null;
  error?: string;
}
