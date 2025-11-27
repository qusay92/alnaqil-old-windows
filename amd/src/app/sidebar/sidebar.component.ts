import { LoginService } from './../services/login.service';
import { Component, OnInit } from '@angular/core';
import { BaseComponent } from 'app/pages/base/base.component';
import { ResourcesService } from 'app/services/resources.service';
import { TranslateService } from '@ngx-translate/core';


export interface RouteInfo {
    path: string;
    title: string;
    icon: string;
    class: string;
}

export var ROUTES: RouteInfo[] = [
    { path: '/dashboard',     title: 'dashboard',         icon: 'fa fa-home',       class: '' },
    { path: '/autos',         title: 'autos',             icon: 'fa fa-car',    class: '' },
    { path: '/containers',    title: 'containers',        icon: 'fa fa-inbox',      class: '' },
    { path: '/clients',       title: 'clients',           icon: 'fa fa-users',    class: '' },
    { path: '/lookups',       title: 'lookups',           icon: 'fa fa-cubes',  class: '' },
    { path: '/resources',     title: 'resources',         icon: 'nc-icon nc-caps-small',  class: '' },
    // { path: '/about',         title: 'About',             icon: 'fa fa-font', class: '' }
];

@Component({
    moduleId: module.id,
    selector: 'sidebar-cmp',
    templateUrl: 'sidebar.component.html',
})

export class SidebarComponent extends BaseComponent implements OnInit {
    public menuItems: any[];
    constructor(public translate: TranslateService,
        loginService: LoginService,
        resource: ResourcesService) {
            super(loginService, translate, resource);
        }
    ngOnInit() {
        if (!this.loginService.isAdmin()) {
            ROUTES = [
                { path: '/dashboard',     title: 'dashboard',         icon: 'fa fa-home',       class: '' },
                { path: '/autos',         title: 'autos',             icon: 'fa fa-car',    class: '' },
                { path: '/containers',    title: 'containers',        icon: 'fa fa-inbox',      class: '' },
                { path: '/clients',       title: 'clients',           icon: 'fa fa-users',    class: '' },
                // { path: '/about',         title: 'About',             icon: 'fa fa-font', class: '' }
            ];
        }
        this.menuItems = ROUTES.filter(menuItem => menuItem);
    }
}
