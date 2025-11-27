import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { BehaviorSubject, Observable } from 'rxjs';
import { ResponseResult, LoginResonse, User } from '../models/models';
import { Router } from '@angular/router';
import { environment } from 'environments/environment';
import * as jwt_decode from "jwt-decode";

@Injectable({
  providedIn: 'root'
})
export class LoginService {

  loggedInUser: LoginResonse = new LoginResonse();
  apiUrl = environment.apiUrl + 'login';

  public currentUserSubject: BehaviorSubject<LoginResonse>;
  public currentUser: Observable<LoginResonse>;

  constructor(private http: HttpClient, private router: Router) {
    this.currentUserSubject = new BehaviorSubject<LoginResonse>(JSON.parse(localStorage.getItem('currentUser')));
    this.currentUser = this.currentUserSubject.asObservable();
  }

  public get currentUserValue(): LoginResonse {
    return this.currentUserSubject.value;
  }

  Register(body): Observable<ResponseResult<LoginResonse>> {
    const url = this.apiUrl + '/register';
    return this.http.post<ResponseResult<LoginResonse>>(url, body);
  }

  Login(body): Observable<ResponseResult<LoginResonse>> {
    const url = this.apiUrl + '/login';
    return this.http.post<ResponseResult<LoginResonse>>(url, body);
  }

  logout() {
    localStorage.removeItem('currentUser');
    this.currentUserSubject.next(null);
    this.router.navigate(['/login']);
  }

  setStorage(item) {
    window.localStorage.setItem("userId", item.data.id.toString());
    window.localStorage.setItem("username", item.data.name);
    window.localStorage.setItem("usertype", item.data.type.toString());
    window.localStorage.setItem("token", item.data.token);
  }

  getToken(): string {
    return window.localStorage.getItem("token");
  }

  getUserType(): string {
    let currentUser = window.localStorage.getItem("currentUser");
    if (currentUser != null && currentUser != '') {
      let obj = JSON.parse(currentUser);
      return obj.type;
    }
    return null;
  }

  isAdmin(): boolean {
    let token = localStorage.getItem('token');
    if (token != undefined && token != null && token != '') {
      let decodedToken = jwt_decode(token);
      if (decodedToken.iss > '2') {
        return false;
      } else {
        return true;
      }
    }
    return false;
  }

}
