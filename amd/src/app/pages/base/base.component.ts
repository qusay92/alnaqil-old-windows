import { ResourcesService } from './../../services/resources.service';
import { Component, OnInit } from '@angular/core';
import { TranslateService } from '@ngx-translate/core';
import { LoginService } from 'app/services/login.service';

@Component({
  selector: 'app-base',
  templateUrl: './base.component.html',
  styleUrls: ['./base.component.scss']
})
export class BaseComponent implements OnInit {

  hasPermission = true;

  constructor(public loginService: LoginService, public translate: TranslateService, public resource: ResourcesService) {
    translate.addLangs(['en', 'ar']);
    translate.setDefaultLang('ar');

    const browserLang = translate.getBrowserLang();
    translate.use('ar');

    if (localStorage.getItem('culture') == 'ar' || localStorage.getItem('culture') == 'en') {
      translate.use(localStorage.getItem('culture'));
    }

    this.resource.currentCulture.subscribe(res => {
      translate.use(res);
      window.location.reload();
    });
  }

  ngOnInit() {
    this.PermissionCheck();
  }

  PermissionCheck() {
    if (!this.loginService.isAdmin()) {
      this.hasPermission = false;
    } else {
      this.hasPermission = true;
    }
  }

}
