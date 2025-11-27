// import { TypographyComponent } from './../../pages/typography/typography.component';
import { ResourcesComponent } from './../../pages/resources/resources.component';
import { HttpClient } from '@angular/common/http';
import { BaseComponent } from './../../pages/base/base.component';
import { ContainerProfileComponent } from 'app/pages/containers/container-profile/container-profile.component';
import { LookupsComponent } from './../../pages/lookups/lookups.component';
import { ClientProfileComponent } from './../../pages/clients/client-profile/client-profile.component';
import { ClientsComponent } from './../../pages/clients/clients.component';
import { ContainersComponent } from './../../pages/containers/containers.component';
import { AutoProfileComponent } from './../../pages/autos/auto-profile/auto-profile.component';
import { CommonModule } from '@angular/common';
import { AutosComponent } from './../../pages/autos/autos.component';
import { NgModule } from '@angular/core';
import { RouterModule } from '@angular/router';

import { AdminLayoutRoutes } from './admin-layout.routing';

import { DashboardComponent }       from '../../pages/dashboard/dashboard.component';
import { UserComponent }            from '../../pages/user/user.component';
import { TableComponent }           from '../../pages/table/table.component';
import { MapsComponent }            from '../../pages/maps/maps.component';
import { NotificationsComponent }   from '../../pages/notifications/notifications.component';
import { TableModule } from 'primeng/table';
import { CheckboxModule } from 'primeng/checkbox';
import { FormsModule } from '@angular/forms';
import { RippleModule } from 'primeng/ripple';
import { ButtonModule } from 'primeng/button';
import { DialogModule } from 'primeng/dialog';
import { ConfirmDialogModule } from 'primeng/confirmdialog';
import { ConfirmationService, MessageService } from 'primeng/api';
import { DropdownModule } from 'primeng/dropdown';
import { CalendarModule } from 'primeng/calendar';
import { FileUploadModule } from 'primeng/fileupload';
import { TooltipModule } from 'primeng/tooltip';
import { SidebarModule } from 'primeng/sidebar';
import { ToggleButtonModule } from 'primeng/togglebutton';
import { AccordionModule } from 'primeng/accordion';
import { TabViewModule } from 'primeng/tabview';
import { GalleriaModule } from 'primeng/galleria';
import { MultiSelectModule } from 'primeng/multiselect';
import { TranslateModule, TranslateLoader, TranslateService } from '@ngx-translate/core';
import { TranslateHttpLoader} from '@ngx-translate/http-loader';
import { environment } from 'environments/environment';

// export function HttpLoaderFactory(http: HttpClient) {
//   return new TranslateHttpLoader(http, environment.resourcePath, '.json');
// }

export function HttpLoaderFactory(http: HttpClient) {
  return new TranslateHttpLoader(http);
}

@NgModule({
  imports: [
    RouterModule.forChild(AdminLayoutRoutes),
    TableModule,
    DropdownModule,
    CalendarModule,
    CommonModule,
    CheckboxModule,
    FileUploadModule,
    FormsModule,
    RippleModule,
    ButtonModule,
    DialogModule,
    TooltipModule,
    SidebarModule,
    TabViewModule,
    GalleriaModule,
    ToggleButtonModule,
    AccordionModule,
    ConfirmDialogModule,
    MultiSelectModule,
    TranslateModule.forRoot({
      loader: {
          provide: TranslateLoader,
          useFactory: HttpLoaderFactory,
          deps: [HttpClient]
      }
    })
  ],
  declarations: [
    DashboardComponent,
    UserComponent,
    TableComponent,
    MapsComponent,
    NotificationsComponent,
    AutosComponent,
    AutoProfileComponent,
    ContainersComponent,
    ClientsComponent,
    ClientProfileComponent,
    LookupsComponent,
    ContainerProfileComponent,
    BaseComponent,
    ResourcesComponent,
    // TypographyComponent
  ],
  exports: [
  ],
  providers: [
    ConfirmationService,
    MessageService,
    TranslateService
  ]
})

export class AdminLayoutModule {}
