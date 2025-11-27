import { Injectable } from '@angular/core';
import { Auto, ResponseResult } from 'app/models/models';
import { Observable } from 'rxjs';
import { HttpClient } from '@angular/common/http';
import { Router } from '@angular/router';
import { environment } from 'environments/environment';

@Injectable({
  providedIn: 'root'
})
export class AutoService {

  search = null;
  apiUrl = environment.apiUrl + 'Autos';

  constructor(private http: HttpClient, private router: Router) { }

  getAllByUser(id, search, isArchive, carStatus, loadPortId): Observable<ResponseResult<any>> {
    let body = {
      id: id,
      search: search,
      isArchive: isArchive,
      carStatus: carStatus,
      loadPortId: loadPortId
    };
    const url = this.apiUrl + '/getAllByUser';
    return this.http.post<ResponseResult<any>>(url, body);
  }

  SaveAuto(model: Auto): Observable<ResponseResult<any>> {
    const url = this.apiUrl + '/SaveAuto';
    return this.http.post<ResponseResult<any>>(url, model);
  }

  Delete(model: Auto[]): Observable<ResponseResult<any>> {
    const url = this.apiUrl + '/Delete';
    return this.http.post<ResponseResult<any>>(url, model);
  }

  GetClients(): Observable<ResponseResult<any>> {
    const url = environment.apiUrl + 'Users' + '/GetClients';
    return this.http.get<ResponseResult<any>>(url);
  }

  GetAutoById(id): Observable<ResponseResult<any>> {
    const url = this.apiUrl + '/GetAutoById/' + id;
    return this.http.get<ResponseResult<any>>(url);
  }

  GetSideMenuByUser(id, search, isArchive): Observable<any> {
    const url = this.apiUrl + '/GetSideMenuByUser/' + id + '/' + isArchive + '/' + search;
    return this.http.get<any>(url);
  }

  GetAllLookups(): Observable<ResponseResult<any>> {
    const url = environment.apiUrl + 'Lookups' + '/GetAll';
    return this.http.get<ResponseResult<any>>(url);
  }

}
