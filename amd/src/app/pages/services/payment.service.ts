import { Payment } from './../../models/models';
import { Injectable } from '@angular/core';
import { PaymentDetails, ResponseResult } from 'app/models/models';
import { Observable } from 'rxjs';
import { HttpClient } from '@angular/common/http';
import { Router } from '@angular/router';
import { environment } from 'environments/environment';

@Injectable({
  providedIn: 'root'
})
export class PaymentService {

  apiUrl = environment.apiUrl + 'Payments';

  constructor(private http: HttpClient, private router: Router) { }

  GetPayment(autoId, paymentType): Observable<ResponseResult<any>> {
    const url = this.apiUrl + '/GetPayment/' + autoId + '/' + paymentType;
    return this.http.get<ResponseResult<any>>(url);
  }

  SavePayment(model: Payment): Observable<ResponseResult<any>> {
    const url = this.apiUrl + '/SavePayment';
    return this.http.post<ResponseResult<any>>(url, model);
  }

  savePaymentDetails(model: PaymentDetails): Observable<ResponseResult<any>> {
    const url = this.apiUrl + '/savePaymentDetails';
    return this.http.post<ResponseResult<any>>(url, model);
  }

  Delete(model: PaymentDetails[]): Observable<ResponseResult<any>> {
    const url = this.apiUrl + '/Delete';
    return this.http.post<ResponseResult<any>>(url, model);
  }

}
