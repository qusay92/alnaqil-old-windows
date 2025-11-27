import { LookupValue } from './../../models/models';
import { Injectable } from '@angular/core';
import { ResponseResult } from 'app/models/models';
import { Observable } from 'rxjs';
import { HttpClient } from '@angular/common/http';
import { Router } from '@angular/router';
import { environment } from 'environments/environment';

@Injectable({
  providedIn: 'root'
})
export class LookupService {

  apiUrl = environment.apiUrl + 'Lookups';

  constructor(private http: HttpClient, private router: Router) { }

  GetAllLookups(): Observable<ResponseResult<any>> { // lookupvalues
    const url = this.apiUrl + '/GetAll';
    return this.http.get<ResponseResult<any>>(url);
  }

  GetLookups(): Observable<ResponseResult<any>> {
    const url = this.apiUrl + '/GetLookups';
    return this.http.get<ResponseResult<any>>(url);
  }

  GetLookupValues(userId, search): Observable<ResponseResult<any>> {
    const url = this.apiUrl + '/GetLookupValues/' + userId + '/' + search;
    return this.http.get<ResponseResult<any>>(url);
  }

  Save(model: LookupValue): Observable<ResponseResult<any>> {
    const url = this.apiUrl + '/Save';
    return this.http.post<ResponseResult<any>>(url, model);
  }

  Delete(model: LookupValue[]): Observable<ResponseResult<any>> {
    const url = this.apiUrl + '/Delete';
    return this.http.post<ResponseResult<any>>(url, model);
  }

}
