import { Injectable } from '@angular/core';
import { User, ResponseResult } from 'app/models/models';
import { Observable } from 'rxjs';
import { HttpClient } from '@angular/common/http';
import { Router } from '@angular/router';
import { environment } from 'environments/environment';

@Injectable({
  providedIn: 'root'
})
export class ClientService {

  search = null;
  infoSearch = null;
  apiUrl = environment.apiUrl + 'Clients';

  constructor(private http: HttpClient, private router: Router) { }

  GetClients(userId, search, hasPermission): Observable<ResponseResult<any>> {
    const url = this.apiUrl + '/GetClients/' + userId + '/' + hasPermission + '/' + search;
    return this.http.get<ResponseResult<any>>(url);
  }

  SaveClient(model: User, editPassword): Observable<ResponseResult<any>> {
    const url = this.apiUrl + '/SaveClient/' + editPassword;
    return this.http.post<ResponseResult<any>>(url, model);
  }

  Delete(model: User[]): Observable<ResponseResult<any>> {
    const url = this.apiUrl + '/Delete';
    return this.http.post<ResponseResult<any>>(url, model);
  }

  GetClientDetails(clientId, search): Observable<ResponseResult<any>> {
    const url = this.apiUrl + '/GetClientDetails/' + clientId + '/' + search;
    return this.http.get<ResponseResult<any>>(url);
  }

  GetClientsInfo(userId, search, hasPermission): Observable<ResponseResult<any>> {
    const url = this.apiUrl + '/GetClientsInfo/' + userId + '/' + hasPermission + '/' + search;
    return this.http.get<ResponseResult<any>>(url);
  }

}
