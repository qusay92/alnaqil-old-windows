import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, Subject } from 'rxjs';
import { ResponseResult, LoginResonse, User } from '../models/models';
import { environment } from 'environments/environment';

@Injectable({
  providedIn: 'root'
})
export class ResourcesService {

  currentCulture = new Subject<string>();
  apiUrl = environment.apiUrl + 'Resources';

  constructor(private http: HttpClient) { }

  HandleResources(pageUrl): Observable<ResponseResult<any>> {
    const url = this.apiUrl + '/HandleResourcesByUrl?url=' + pageUrl;
    return this.http.get<ResponseResult<LoginResonse>>(url);
  }

  GetResources(search): Observable<ResponseResult<any>> {
    const url = this.apiUrl + '/GetResources/' + search;
    return this.http.get<ResponseResult<LoginResonse>>(url);
  }

  SaveResource(body, isNew): Observable<ResponseResult<any>> {
    const url = this.apiUrl + '/SaveResource/' + isNew;
    return this.http.post<ResponseResult<LoginResonse>>(url, body);
  }

}
