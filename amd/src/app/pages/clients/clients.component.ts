import { ClientService } from './../services/client.service';
import { User, StatusType, UserType } from './../../models/models';
import { Component, OnDestroy, OnInit, ViewChild } from '@angular/core';
import { Table } from 'primeng/table';
import { NgxSpinnerService } from "ngx-spinner";
import { ConfirmationService, MessageService } from 'primeng/api';
import { ToastrService } from 'ngx-toastr';
import { Router } from '@angular/router';
import { BaseComponent } from '../base/base.component';
import { LoginService } from 'app/services/login.service';
import { ResourcesService } from 'app/services/resources.service';
import { TranslateService } from '@ngx-translate/core';

@Component({
  selector: 'app-clients',
  templateUrl: './clients.component.html',
  styleUrls: ['./clients.component.scss']
})
export class ClientsComponent extends BaseComponent implements OnInit, OnDestroy {

  clients: any[];
  clientsInfo: any[];
  cols: any[];
  infoCols: any[];
  footerCols: any[];
  selectedClients: any[];
  footer: any[];

  @ViewChild('dt') table: Table;

  showDialog = false;

  model: User = new User();
  clonedModel: User = new User();

  disableSave = true;
  enableEditPassword = false;
  originalPassword = null;
  editPasswordValue = false;

  constructor(private confirmationService: ConfirmationService,
    public clientService: ClientService,
    private spinner: NgxSpinnerService,
    private toastr: ToastrService,
    private router: Router,
    public translate: TranslateService,
    loginService: LoginService,
    resource: ResourcesService) {
      super(loginService, translate, resource);
      this.PermissionCheck();
    }

  ngOnInit() {
    this.InitializeModel();
    this.InitCols();
    this.LoadClients();
  }

  InitializeModel() {
    this.model.id = 0;
    this.model.name = null;
    this.model.userName = null;
    this.model.password = null;
    this.model.address = null;
    this.model.mobile = null;
    this.model.type = UserType.Client;
    this.model.groupId = 1;
    this.model.creationUserId = null;
    this.model.creationDate = null;
    this.model.modificationUserId = null;
    this.model.modificationDate = null;
  }

  InitCols() {
    this.cols = [
      { field: 'id', header: 'Id', hidden: true },
      { field: 'name', header: 'name' },
      { field: 'userName', header: 'username' },
      { field: 'address', header: 'address' },
      { field: 'mobile', header: 'mobile' },
    ];

    this.infoCols = [
      { field: 'id', header: 'Id', hidden: true },
      { field: 'name', header: 'name' },
      { field: 'carCount', header: 'numofautos' },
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

    this.footerCols = [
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
  }

  LoadClients(search = "", showPinner = true) {
    search = (this.clientService.search != null) ? this.clientService.search : search;
    const userId = localStorage.getItem('userId');
    if (showPinner) {
      this.spinner.show();
    }
    this.clientService.GetClients(parseInt(userId), search, this.hasPermission).subscribe(res => {
      this.spinner.hide();
      if (res && res.status == StatusType.Success) {
        this.clients = res.data;
      }
    }, err => {
      this.spinner.hide();
    });
  }

  LoadClientsInfo(search = "", showPinner = true) {
    search = (this.clientService.infoSearch != null) ? this.clientService.infoSearch : search;
    const userId = localStorage.getItem('userId');
    if (showPinner) {
      this.spinner.show();
    }
    this.clientService.GetClientsInfo(parseInt(userId), search, this.hasPermission).subscribe(res => {
      this.spinner.hide();
      if (res && res.status == StatusType.Success) {
        this.footer = [];
        this.clientsInfo = res.data.infoDetails;
        if (res.data.infoFooter != null && res.data.infoFooter != undefined) {
          this.footer.push(res.data.infoFooter);
        }
      }
    }, err => {
      this.spinner.hide();
    });
  }

  filterGlobal(evt) {
    this.LoadClients(evt, false);
  }

  filterGlobalInfo(evt) {
    this.LoadClientsInfo(evt, false)
  }

  deleteRows() {
    this.translate.get('areyousureyouwanttodeletetheselectedrecords?').subscribe(tr => {
      this.confirmationService.confirm({
        message: tr,
        accept: () => {
          this.clientService.Delete(this.selectedClients).subscribe(res => {
            if (res && res.status == StatusType.Success) {
              this.clients = res.data;
              this.selectedClients = [];
              this.LoadClients("");
              this.translate.get(['deletedsuccessfully']).subscribe(trns => {
                this.toastr.success('', trns['deletedsuccessfully']);
              });
            } else {
              if (res.status == StatusType.Failed && res.errors && res.errors.length > 0) {
                for (let i = 0 ; i < res.errors.length ; i++) {
                  this.translate.get(res.errors[i]).subscribe(trnsl => {
                    this.toastr.error('', trnsl);
                  });
                }
              }
            }
          }, err => {
          });
        }
      });
    });
  }

  openNew() {
    this.enableEditPassword = true;
    this.model = new User();
    this.model.type = UserType.Client;
    this.model.groupId = 1;
    this.model.creationUserId = null;
    this.showDialog = true;
    this.disableSave = true;
  }

  editRow(row) {
    this.editPasswordValue = false;
    this.enableEditPassword = false;
    this.clonedModel = Object.assign({}, row);
    this.model = this.clonedModel;
    this.showDialog = true;
    this.validationCheck();
  }

  onEditPasswordChanged(evt) {
    if (evt.checked) {
      this.enableEditPassword = true;
      this.originalPassword = this.model.password;
      this.model.password = null;
    } else {
      this.enableEditPassword = false;
      this.model.password = this.originalPassword;
    }
    this.validationCheck();
  }

  hideDialog() {
    this.showDialog = false;
  }

  saveClient(showToast = true, toastMessage = "") {
    this.spinner.show();
    this.clientService.SaveClient(this.model, this.editPasswordValue).subscribe(res => {
      this.spinner.hide();
      if (res && res.status == StatusType.Success) {
        this.LoadClients("", false);
        this.showDialog = false;
        if (showToast) {
          this.translate.get(['savedsuccessfully', 'updatedsuccessfully']).subscribe(trns => {
            this.toastr.success('', ((this.model.id < 1) || (this.model.id == null) || (this.model.id == undefined)) ? trns['savedsuccessfully'] : trns['updatedsuccessfully']);
          });
        } else {
          this.translate.get([toastMessage]).subscribe(trns => {
            this.toastr.success('', trns[toastMessage]);
          });
        }
      } else {
        if (res.status == StatusType.Failed && res.errors && res.errors.length > 0) {
          for (let i = 0 ; i < res.errors.length ; i++) {
            this.toastr.error('', res.errors[i]);
          }
        }
      }
    }, err => {
      this.spinner.hide();
    });
  }

  onRowClick(row) {
    this.router.navigate(['/client/' + row.id]);
  }

  validationCheck() {
    if (((this.model.name == null) || (this.model.name == ''))
    || ((this.model.userName == null) || (this.model.userName == ''))
    || ((this.model.password == null) || (this.model.password == ''))) {
      this.disableSave = true;
    } else {
      this.disableSave = false;
    }
  }

  onTabChange(evt) {
    if (evt.index == 0) {
      this.LoadClients();
    } else {
      this.LoadClientsInfo();
    }
  }

  ngOnDestroy() {
    if (this.router && this.router.url && this.router.url != null && this.router.url != undefined && this.router.url != '' && this.router.url.includes('client')) {
    } else {
      this.clientService.search = null;
      this.clientService.infoSearch = null;
    }
  }

}
