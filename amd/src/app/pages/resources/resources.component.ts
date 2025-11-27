import { ResourcesService } from './../../services/resources.service';
import { LoginService } from 'app/services/login.service';
import { ResourceParamDto, StatusType } from './../../models/models';
import { Component, ElementRef, OnInit, ViewChild } from '@angular/core';
import { Table } from 'primeng/table';
import { NgxSpinnerService } from "ngx-spinner";
import { ConfirmationService, SelectItem } from 'primeng/api';
import { ToastrService } from 'ngx-toastr';
import { BaseComponent } from '../base/base.component';
import { TranslateService } from '@ngx-translate/core';

@Component({
  selector: 'app-resources',
  templateUrl: './resources.component.html',
  styleUrls: ['./resources.component.scss']
})
export class ResourcesComponent extends BaseComponent implements OnInit {

  resources: any[];

  cols: any[];
  selectedResources: any[];

  @ViewChild('dt') table: Table;
  @ViewChild('key') searchElement: ElementRef;

  showDialog = false;

  model: ResourceParamDto = new ResourceParamDto();
  clonedModel: ResourceParamDto = new ResourceParamDto();

  search = null;

  disableSave = true;
  isUpdate = false;

  constructor(private confirmationService: ConfirmationService,
    private spinner: NgxSpinnerService,
    private toastr: ToastrService,
    public translate: TranslateService,
    loginService: LoginService,
    public resourceService: ResourcesService) {
      super(loginService, translate, resourceService);
      this.PermissionCheck();
    }

  ngOnInit() {
    this.InitializeModel();
    this.LoadResources();
    this.InitCols();
  }

  InitializeModel() {
    this.model.key = null;
    this.model.english = null;
    this.model.arabic = null;
  }

  LoadResources(search = "", showPinner = true) {
    search = (this.search != null) ? this.search : search;
    if (showPinner) {
      this.spinner.show();
    }
    const userId = localStorage.getItem('userId');
    this.resource.GetResources(search).subscribe(res => {
      this.resources = res.data;
      this.spinner.hide();
    }, err => {
      this.spinner.hide();
    });
  }

  InitCols() {
    this.cols = [
      { field: 'key', header: 'key' },
      { field: 'english', header: 'english' },
      { field: 'arabic', header: 'arabic' }
    ];
  }

  filterGlobal(evt) {
    this.LoadResources(evt, false);
  }

  editRow(row) {
    this.isUpdate = true;
    this.clonedModel = Object.assign({}, row);
    this.model = this.clonedModel;
    this.showDialog = true;
    this.validationCheck();
  }

  openNew() {
    this.isUpdate = false;
    this.model = new ResourceParamDto();
    this.showDialog = true;
    this.disableSave = true;
  }

  hideDialog() {
    this.showDialog = false;
  }

  saveResource(showToast = true) {
    if (!this.disableSave) {
      this.spinner.show();
      this.resourceService.SaveResource(this.model, !this.isUpdate).subscribe(res => {
        if (res && res.status == StatusType.Success) {
          this.LoadResources("");
          if (showToast) {
            this.translate.get(['savedsuccessfully', 'updatedsuccessfully']).subscribe(trns => {
              this.toastr.success('', (!this.isUpdate || (this.model.key == null) || (this.model.key == undefined)) ? trns['savedsuccessfully'] : trns['updatedsuccessfully']);
            });
          }
          if (this.isUpdate) {
            this.showDialog = false;
          } else {
            this.openNew();
            this.searchElement.nativeElement.focus();
          }
        } else {
          this.spinner.hide();
          if (res && res.errors && res.errors.length > 0) {
            for (let i = 0 ; i < res.errors.length ; i++) {
              this.translate.get(res.errors[i]).subscribe(trns => {
                this.toastr.error('', trns);
              });
            }
          }
        }
      }, err => {
        this.spinner.hide();
      });
    }
  }

  validationCheck() {
    if ((this.model.key == '') || (this.model.key == null) || (this.model.key == undefined)
        || (this.model.english == '') || (this.model.english == null) || (this.model.english == undefined)
        || (this.model.arabic == '') || (this.model.arabic == null) || (this.model.arabic == undefined)) {
      this.disableSave = true;
    } else {
      this.disableSave = false;
    }
  }

}
