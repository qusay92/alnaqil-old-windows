import { environment } from './../../../environments/environment';
import { Injectable } from '@angular/core';
import { ResponseResult, Container } from 'app/models/models';
import { Observable } from 'rxjs';
import { HttpClient } from '@angular/common/http';
import { Router } from '@angular/router';

@Injectable({
  providedIn: 'root'
})
export class ContainerImagesService {

  apiUrl = environment.apiUrl + 'ContainerImages';

  constructor(private http: HttpClient, private router: Router) { }

  getImagesByContainer(id): Observable<ResponseResult<any[]>> {
    const url = this.apiUrl + '/GetImagesByContainer/' + id;
    return this.http.get<ResponseResult<any[]>>(url);
  }

  DeleteContainerImage(id: any): Observable<ResponseResult<any>> {
    const url = this.apiUrl + '/DeleteContainerImage/' + id;
    return this.http.get<ResponseResult<any>>(url);
  }

  DeleteAllImages(id: any): Observable<ResponseResult<any>> {
    const url = this.apiUrl + '/DeleteAllImages/' + id;
    return this.http.get<ResponseResult<any>>(url);
  }

  DeleteContainersImages(model: Container[]): Observable<ResponseResult<any>> {
    const url = this.apiUrl + '/DeleteContainersImages';
    return this.http.post<ResponseResult<any>>(url, model);
  }

}
