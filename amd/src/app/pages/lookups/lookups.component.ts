import { LookupValue } from './../../models/models';
import { LookupService } from './../services/lookup.service';
import { Component, OnInit } from '@angular/core';
import { ConfirmationService, SelectItem } from 'primeng/api';
import { ToastrService } from 'ngx-toastr';
import { NgxSpinnerService } from 'ngx-spinner';
import { StatusType } from 'app/models/models';
import { BaseComponent } from '../base/base.component';
import { TranslateService } from '@ngx-translate/core';
import { LoginService } from 'app/services/login.service';
import { ResourcesService } from 'app/services/resources.service';

@Component({
  selector: 'app-lookups',
  templateUrl: './lookups.component.html',
  styleUrls: ['./lookups.component.scss']
})
export class LookupsComponent extends BaseComponent implements OnInit {

  cols: any[];
  lookupvalues: any[];
  selectedLookupvalues: any[];

  model: LookupValue = new LookupValue();
  clonedModel: LookupValue = new LookupValue();

  lookups: SelectItem[] = [{label: 'select...', value: null}];

  search = null;

  showDialog = false;
  disableSave = true;

  constructor(private lookupService: LookupService,
    private toastr: ToastrService,
    private spinner: NgxSpinnerService,
    private confirmationService: ConfirmationService,
    public translate: TranslateService,
    loginService: LoginService,
    resource: ResourcesService) {
      super(loginService, translate, resource);
      this.PermissionCheck();
    }

  ngOnInit() {
    this.InitializeModel();
    this.InitCols();
    this.GetLookupValues();
    this.GetLookups();
  }

  InitializeModel() {
    this.model.id = 0;
    this.model.name = null;
    this.model.code = null;
    this.model.lookupId = 0;
  }

  InitCols() {
    this.cols = [
      { field: 'id', header: 'Id', hidden: true },
      { field: 'lookupName', header: 'type' },
      { field: 'name', header: 'value' }
    ];
  }

  GetLookupValues(search = "", showPinner = true) {
    search = (this.search != null) ? this.search : search;
    const userId = localStorage.getItem('userId');
    if (showPinner) {
      this.spinner.show();
    }
    this.lookupService.GetLookupValues(parseInt(userId), search).subscribe(res => {
      this.spinner.hide();
      if (res && res.status == StatusType.Success) {
        this.lookupvalues = res.data;
      }
    }, err => {
      this.spinner.hide();
    });
  }

  GetLookups() {
    this.lookupService.GetLookups().subscribe(res => {
      if (res && res.status == StatusType.Success && res.data && res.data.length > 0) {
        for (let i = 0 ; i < res.data.length ; i++) {
          this.lookups.push({label: res.data[i].name, value: res.data[i].id});
        }
      }
    }, err => {
    });
  }

  filterGlobal(evt) {
    this.GetLookupValues(evt, false);
  }

  saveLookup(showToast = true, toastMessage = "") {
    this.spinner.show();
    this.lookupService.Save(this.model).subscribe(res => {
      if (res && res.status == StatusType.Success) {
        this.GetLookupValues("", true);
        this.showDialog = false;
        if (showToast) {
          this.toastr.success('', ((this.model.id < 1) || (this.model.id == null) || (this.model.id == undefined)) ? 'Saved successfully' : 'Updated successfully');
        } else {
          this.toastr.success('', toastMessage);
        }
      } else {
        this.spinner.hide();
      }
    }, err => {
      this.spinner.hide();
    });
  }

  deleteRows() {
    this.confirmationService.confirm({
      message: 'Are you sure that you want to delete the selected record(s)?',
      accept: () => {
        this.lookupService.Delete(this.selectedLookupvalues).subscribe(res => {
          if (res && res.status == StatusType.Success) {
            this.lookupvalues = res.data;
            this.selectedLookupvalues = [];
            this.GetLookupValues("", false);
            this.toastr.success('', 'Deleted successfully');
          } else if ((res.status == StatusType.Failed) && (res.errors != null) && (res.errors.length > 0)) {
            for (let i = 0 ; i < res.errors.length ; i++) {
              this.toastr.error('', res.errors[i]);
            }
          }
        }, err => {
        });
      }
    });
  }

  openNew() {
    this.model = new LookupValue();
    this.showDialog = true;
    this.disableSave = true;
  }

  editRow(row) {
    this.clonedModel = Object.assign({}, row);
    this.model = this.clonedModel;
    this.showDialog = true;
    this.validationCheck();
  }

  hideDialog() {
    this.showDialog = false;
  }

  validationCheck() {
    if (((this.model.name == null) || (this.model.name == ''))
    || ((this.model.lookupId == null) || (this.model.lookupId == 0))) {
      this.disableSave = true;
    } else {
      this.disableSave = false;
    }
  }

}
