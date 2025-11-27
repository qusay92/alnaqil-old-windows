import { Injectable } from '@angular/core';
import { Container, ResponseResult } from 'app/models/models';
import { Observable } from 'rxjs';
import { HttpClient } from '@angular/common/http';
import { Router } from '@angular/router';
import { environment } from 'environments/environment';

@Injectable({
  providedIn: 'root'
})
export class ContainerService {

  search = null;
  apiUrl = environment.apiUrl + 'Containers';

  constructor(private http: HttpClient, private router: Router) { }

  getAllByUser(id, search, isArchive, containerStatus, departurePortId): Observable<ResponseResult<any>> {
    let body = {
      id: id,
      search: search,
      isArchive: isArchive,
      containerStatus: containerStatus,
      departurePortId: departurePortId
    };
    const url = this.apiUrl + '/getAllByUser';
    return this.http.post<ResponseResult<any>>(url, body);
  }

  SaveContainer(model: Container): Observable<ResponseResult<any>> {
    const url = this.apiUrl + '/SaveContainer';
    return this.http.post<ResponseResult<any>>(url, model);
  }

  GetSideMenuByUser(id, search, isArchive): Observable<any> {
    const url = this.apiUrl + '/GetSideMenuByUser/' + id + '/' + isArchive + '/' + search;
    return this.http.get<any>(url);
  }

  Delete(model: Container[]): Observable<ResponseResult<any>> {
    const url = this.apiUrl + '/Delete';
    return this.http.post<ResponseResult<any>>(url, model);
  }

  GetContainerById(id): Observable<ResponseResult<any>> {
    const url = this.apiUrl + '/GetContainerById/' + id;
    return this.http.get<ResponseResult<any>>(url);
  }

}
