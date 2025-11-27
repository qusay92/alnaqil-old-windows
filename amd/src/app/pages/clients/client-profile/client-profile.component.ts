import { PaymentService } from './../../services/payment.service';
import { Payment, PaymentDetails, PaymentType, StatusType } from './../../../models/models';
import { ActivatedRoute, Router } from '@angular/router';
import { Component, OnInit, ViewChild } from '@angular/core';
import { NgxSpinnerService } from 'ngx-spinner';
import { ConfirmationService, MessageService, SelectItem } from 'primeng/api';
import { ToastrService } from 'ngx-toastr';
import { Table } from 'primeng/table';
import { ClientService } from 'app/pages/services/client.service';
import { LoginService } from 'app/services/login.service';
import { BaseComponent } from 'app/pages/base/base.component';
import { ResourcesService } from 'app/services/resources.service';
import { TranslateService } from '@ngx-translate/core';

@Component({
  selector: 'app-client-profile',
  templateUrl: './client-profile.component.html',
  styleUrls: ['./client-profile.component.scss']
})
export class ClientProfileComponent extends BaseComponent implements OnInit {

  cardTitle = '';
  clientId: number;

  header: any[];
  details: any[];
  footer: any[];

  search = null;

  headerCols = [
    { field: 'total', header: 'total' },
    { field: 'payed', header: 'payed' },
    { field: 'required', header: 'required' },
    { field: 'customsClearance', header: 'customsclearance' },
    { field: 'purchaseOrder', header: 'purchaseorder' },
    { field: 'fees', header: 'fees' },
    { field: 'innerFreight', header: 'innerfreight' },
    { field: 'purchasePrice', header: 'purchaseprice' },
    { field: 'seaFreight', header: 'seafreight' },
    { field: 'storageFees', header: 'storagefees' },
    { field: 'other', header: 'other' }
  ];

  detailsCols = [
    { field: 'car', header: 'car' },
    { field: 'vin', header: 'vinno' },
    { field: 'lot', header: 'lot' },
    { field: 'container', header: 'container' },
    { field: 'buyDate', header: 'buydate', dateColumn: true },
    { field: 'arrivalDate', header: 'arrivaldate', dateColumn: true },
    { field: 'loadPort', header: 'loadport' },
    { field: 'city', header: 'city' },
    { field: 'destination', header: 'destination' },
    { field: 'total', header: 'total' },
    { field: 'payed', header: 'payed' },
    { field: 'required', header: 'required' },
    { field: 'customsClearance', header: 'customsclearance' },
    { field: 'purchaseOrder', header: 'purchaseorder' },
    { field: 'fees', header: 'fees' },
    { field: 'innerFreight', header: 'innerfreight' },
    { field: 'purchasePrice', header: 'purchaseprice' },
    { field: 'seaFreight', header: 'seafreight' },
    { field: 'storageFees', header: 'storagefees' },
    { field: 'other', header: 'other' }
  ];

  footerCols = [
    { field: 'total', header: 'Total' },
    { field: 'payed', header: 'payed' },
    { field: 'required', header: 'required' },
    { field: 'customsClearance', header: 'customsclearance' },
    { field: 'purchaseOrder', header: 'purchaseorder' },
    { field: 'fees', header: 'fees' },
    { field: 'innerFreight', header: 'innerfreight' },
    { field: 'purchasePrice', header: 'purchaseprice' },
    { field: 'seaFreight', header: 'seafreight' },
    { field: 'storageFees', header: 'storagefees' },
    { field: 'other', header: 'other' }
  ];

  constructor(private spinner: NgxSpinnerService,
    private router: Router,
    private activatedRoute: ActivatedRoute,
    private clientService: ClientService,
    public translate: TranslateService,
    loginService: LoginService,
    resource: ResourcesService) {
      super(loginService, translate, resource);
      this.PermissionCheck();
      this.clientId = parseInt(this.activatedRoute.snapshot.params['id']);
    }

  ngOnInit() {
    this.getClientDetails();
  }

  getClientDetails(search = '', showSpinner = true) {
    if (showSpinner) {
      this.spinner.show();
    }
    this.clientService.GetClientDetails(this.clientId, search).subscribe(res => {
      this.spinner.hide();
      if (res && res.status == StatusType.Success && res.data) {
        this.header = [];
        this.footer = [];
        this.cardTitle = res.data.clientName;
        this.details = res.data.details;
        if (res.data.header != null && res.data.header != undefined) {
          this.header.push(res.data.header);
        }
        if (res.data.footer != null && res.data.footer != undefined) {
          this.footer.push(res.data.footer);
        }
      }
      }, err => {
        this.spinner.hide();
      });
  }

  filterGlobal(evt) {
    this.getClientDetails(evt, false);
  }

  back() {
    this.router.navigate(['/clients']);
  }

}
