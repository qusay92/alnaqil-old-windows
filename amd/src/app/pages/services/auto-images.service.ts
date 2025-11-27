import { environment } from './../../../environments/environment';
import { Injectable } from '@angular/core';
import { Auto, ResponseResult } from 'app/models/models';
import { Observable } from 'rxjs';
import { HttpClient } from '@angular/common/http';
import { Router } from '@angular/router';

@Injectable({
  providedIn: 'root'
})
export class AutoImagesService {

  apiUrl = environment.apiUrl + 'AutoImages';

  constructor(private http: HttpClient, private router: Router) { }

  getImagesByAuto(id): Observable<ResponseResult<any[]>> {
    const url = this.apiUrl + '/GetImagesByAuto/' + id;
    return this.http.get<ResponseResult<any[]>>(url);
  }

  DeleteAutoImage(id: any): Observable<ResponseResult<any>> {
    const url = this.apiUrl + '/DeleteAutoImage/' + id;
    return this.http.get<ResponseResult<any>>(url);
  }

  DeleteAllImages(id: any): Observable<ResponseResult<any>> {
    const url = this.apiUrl + '/DeleteAllImages/' + id;
    return this.http.get<ResponseResult<any>>(url);
  }

  DeleteAutosImages(model: Auto[]): Observable<ResponseResult<any>> {
    const url = this.apiUrl + '/DeleteAutosImages';
    return this.http.post<ResponseResult<any>>(url, model);
  }

}
