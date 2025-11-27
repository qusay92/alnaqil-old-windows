import { Component, OnInit } from "@angular/core";
import { Router } from "@angular/router";
import { TranslateService } from "@ngx-translate/core";
import { GlobalService } from "app/global.service";
import { LoginService } from "app/services/login.service";
import { ResourcesService } from "app/services/resources.service";
import { NgxSpinnerService } from "ngx-spinner";
import { ToastrService } from "ngx-toastr";
import { BaseComponent } from "../base/base.component";

@Component({
  selector: "typography-cmp",
  moduleId: module.id,
  templateUrl: "typography.component.html",
  styleUrls: ["./typography.component.css"],
})
export class TypographyComponent extends BaseComponent implements OnInit {

  selectedCulture = "ar";

  constructor(
    private toastr: ToastrService,
    loginService: LoginService,
    private router: Router,
    private globalService: GlobalService,
    private spinner: NgxSpinnerService,
    public translate: TranslateService,
    resource: ResourcesService
  ) {
    super(loginService, translate, resource);
    this.PermissionCheck();
  }

  ngOnInit() {
    let culture = localStorage.getItem("culture");
    if (culture != null && culture != undefined && culture != "") {
      localStorage.setItem("culture", culture);
      this.selectedCulture = culture;
    }
  }

  navigateTo(num) {
    if (num == 1) {
      this.router.navigate(["/login"]);
    } else {
      this.router.navigate(["/about"]);
    }
  }

  OnCultureChange(evt) {
    localStorage.setItem("culture", evt);
    this.resource.currentCulture.next(evt);
  }
}
