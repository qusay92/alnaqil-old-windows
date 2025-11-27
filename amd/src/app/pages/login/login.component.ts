import { GlobalService } from './../../global.service';
import { Component, OnDestroy, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { StatusType, UserType } from 'app/models/models';
import { LoginService } from 'app/services/login.service';
import { ToastrService } from 'ngx-toastr';
import { NgxSpinnerService } from 'ngx-spinner';
import { ResourcesService } from 'app/services/resources.service';
import { BaseComponent } from '../base/base.component';
import { TranslateService } from '@ngx-translate/core';
import { SelectItem } from 'primeng/api';

@Component({
  selector: 'app-login',
  templateUrl: './login.component.html',
  styleUrls: ['./login.component.css']
})
export class LoginComponent extends BaseComponent implements OnInit, OnDestroy {

  name;
  password;

  initDate: Date = new Date();

  selectedCulture = 'ar';

  constructor(private toastr: ToastrService,
    loginService: LoginService,
    private router: Router,
    private globalService: GlobalService,
    private spinner: NgxSpinnerService,
    public translate: TranslateService,
    resource: ResourcesService) {
      super(loginService, translate, resource);
      this.PermissionCheck();
    }

  ngOnInit() {
    this.globalService.username = null;
    let culture = localStorage.getItem('culture');
    window.localStorage.clear();
    if (culture != null && culture != undefined && culture != '') {
      localStorage.setItem('culture', culture);
      this.selectedCulture = culture;
    }
  }

  login(event) {
    if (this.name == null || this.name == '') {
      this.translate.get('nameisrequired').subscribe(res => {
        this.toastr.warning('', res);
      });
    } else if (this.password == null || this.password == '') {
      this.translate.get('passwordisrequired').subscribe(res => {
        this.toastr.warning('', res);
      });
    } else {
      let body = {
        name: this.name,
        password: this.password,
      };
      this.spinner.show();
      this.loginService.Login(body).subscribe(
        item => {
          this.spinner.hide();
          if (item && item.status == StatusType.Success) {
            this.globalService.username = item.data.name;
            this.loginService.setStorage(item);
            this.translate.get('loggedinsuccessfully').subscribe(res => {
              this.toastr.success('', res);
            });
            this.resource.HandleResources('url').subscribe(res => {});
            if (item.data.type == UserType.Admin) {
              this.router.navigate(['/dashboard']);
            } else {
              this.router.navigate(['/dashboard']);
            }
            localStorage.setItem('currentUser', JSON.stringify(item.data));
            this.loginService.currentUserSubject.next(item.data);
          } else {
            if (item && item.errors && item.errors.length > 0) {
              for (let i = 0 ; i < item.errors.length ; i++) {
                this.translate.get(item.errors[i]).subscribe(res => {
                  this.toastr.error('', res);
                });
              }
            }
          }
        }, err => {
          this.spinner.hide();
          this.translate.get('somethingwentwrong,contactadmin').subscribe(res => {
            this.toastr.error('', res);
          });
        }
      )
    }
  }

  navigateTo(num) {
    if (num == 1) {
      this.router.navigate(['/login']);
    } else {
      this.router.navigate(['/about']);
    }
  }

  OnCultureChange(evt) {
    localStorage.setItem('culture', evt);
    this.resource.currentCulture.next(evt);
  }

  ngOnDestroy() {
    this.name = null;
    this.password = null;
  }

}
