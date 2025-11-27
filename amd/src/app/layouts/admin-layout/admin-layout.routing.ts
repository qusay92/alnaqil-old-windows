import { LookupsComponent } from './../../pages/lookups/lookups.component';
import { ClientProfileComponent } from './../../pages/clients/client-profile/client-profile.component';
import { ClientsComponent } from './../../pages/clients/clients.component';
import { ContainersComponent } from './../../pages/containers/containers.component';
import { AutoProfileComponent } from './../../pages/autos/auto-profile/auto-profile.component';
import { AutosComponent } from './../../pages/autos/autos.component';
import { AuthService } from './../../services/auth.service';
import { Routes } from '@angular/router';

import { DashboardComponent } from '../../pages/dashboard/dashboard.component';
import { TableComponent } from '../../pages/table/table.component';
import { TypographyComponent } from '../../pages/typography/typography.component';
import { ContainerProfileComponent } from 'app/pages/containers/container-profile/container-profile.component';
import { ResourcesComponent } from 'app/pages/resources/resources.component';

export const AdminLayoutRoutes: Routes = [
    { path: 'dashboard',      component: DashboardComponent, canActivate: [AuthService] },
    { path: 'lookups',        component: LookupsComponent, canActivate: [AuthService] },
    { path: 'table',          component: TableComponent, canActivate: [AuthService] },
    { path: 'autos',          component: AutosComponent, canActivate: [AuthService] },
    { path: 'auto/:id',       component: AutoProfileComponent, canActivate: [AuthService] },
    { path: 'containers',     component: ContainersComponent, canActivate: [AuthService] },
    { path: 'clients',        component: ClientsComponent, canActivate: [AuthService] },
    { path: 'client/:id',     component: ClientProfileComponent, canActivate: [AuthService] },
    { path: 'container/:id',  component: ContainerProfileComponent, canActivate: [AuthService] },
    { path: 'resources',      component: ResourcesComponent, canActivate: [AuthService] }
    // { path: 'about',          component: TypographyComponent }
];
