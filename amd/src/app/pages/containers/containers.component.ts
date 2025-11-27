import { AutoService } from './../services/auto.service';
import { ContainerService } from './../services/container.service';
import { Container, StatusType } from './../../models/models';
import { Component, OnDestroy, OnInit, ViewChild } from '@angular/core';
import { ConfirmationService, SelectItem } from 'primeng/api';
import { Table } from 'primeng/table';
import { FileUpload } from 'primeng/fileupload';
import { NgxSpinnerService } from 'ngx-spinner';
import { LookupService } from '../services/lookup.service';
import { UploadService } from '../services/upload.service';
import { ToastrService } from 'ngx-toastr';
import { Router } from '@angular/router';
import { environment } from 'environments/environment';
import { BaseComponent } from '../base/base.component';
import { LoginService } from 'app/services/login.service';
import { TranslateService } from '@ngx-translate/core';
import { ResourcesService } from 'app/services/resources.service';
import { ContainerImagesService } from '../services/container-images.service';

@Component({
  selector: 'app-containers',
  templateUrl: './containers.component.html',
  styleUrls: ['./containers.component.scss']
})
export class ContainersComponent extends BaseComponent implements OnInit, OnDestroy {

  containers: any[];

  cols: any[];
  selectedContainers: any[];

  @ViewChild('dt') table: Table;

  showDialog = false;

  depaturePortList: SelectItem[] = [{label: 'select...', value: null}];
  destinationList: SelectItem[] = [{label: 'select...', value: null}];
  shippingCompanyList: SelectItem[] = [{label: 'select...', value: null}];
  autoList: SelectItem[] = [];

  model: Container = new Container();
  clonedModel: Container = new Container();

  showArchive = 0;
  
  visibleSidebar;

  sideMenuList: any[] = [];

  @ViewChild('fileInput') fileInput: FileUpload;
  files: File[] = [];

  formData = new FormData();

  disableSave = true;

  constructor(private confirmationService: ConfirmationService,
    public containerService: ContainerService,
    private containerImagesService: ContainerImagesService,
    private spinner: NgxSpinnerService,
    private lookupService: LookupService,
    private uploadService: UploadService,
    private toastr: ToastrService,
    private autoService: AutoService,
    private router: Router,
    public translate: TranslateService,
    loginService: LoginService,
    resource: ResourcesService) {
      super(loginService, translate, resource);
      this.PermissionCheck();
    }

  ngOnInit() {
    this.TranslateVariables();
    this.InitializeModel();
    this.LoadContainers();
    this.InitCols();
    this.LoadLookups();
    this.LoadAutos();
    this.LoadSideMenu();
  }

  TranslateVariables() {
    this.translate.get(['select...']).subscribe(res => {
      this.depaturePortList = [{label: res['select...'], value: null}];
      this.destinationList = [{label: res['select...'], value: null}];
      this.shippingCompanyList = [{label: res['select...'], value: null}];
    });
  }

  InitializeModel() {
    this.model.id = 0;
    this.model.creationUserId = parseInt(localStorage.getItem('userId'));
    this.model.creationDate = null;
    this.model.modificationUserId = null;
    this.model.modificationDate = null;
    this.model.destinationId = 0;
    this.model.name = null;
    this.model.arrivalDate = new Date();
    this.model.bookNo = '';
    this.model.serialNumber = null;
    this.model.shippingCompanyId = 0;
    this.model.departurePortId = 0;
    this.model.destinationId = 0;
    this.model.departureDate = null;
    this.model.status = 1;
    this.model.isArchive = 0;
    this.model.autoIds = [];
  }

  InitCols() {
    this.cols = [
      { field: 'id', header: 'Id', hidden: true },
      { field: 'image', header: 'image', imageColumn: true },
      { field: 'serialNumber', header: 'serial' },
      { field: 'bookNo', header: 'bookno' },
      { field: 'departurePortName', header: 'departureport' },
      { field: 'destinationName', header: 'destination' },
      { field: 'shippingCompanyName', header: 'shippingcompany' },
      { field: 'containerStatusStr', header: 'status' },
      { field: 'autoVinNos', header: 'autos', listColumn: true },
      { field: 'departureDate', header: 'departuredate', dateColumn: true },
      { field: 'arrivalDate', header: 'arrivaldate', dateColumn: true },
    ];
  }

  LoadContainers(search = "", showPinner = true, isArchive = this.showArchive, containerStatus = 0, departurePortId = 0) {
    isArchive = ((<any>isArchive == true) || (isArchive == 1)) ? 1 : 0;
    search = (this.containerService.search != null) ? this.containerService.search : search;
    if (showPinner) {
      this.spinner.show();
    }
    const userId = localStorage.getItem('userId');
    this.containerService.getAllByUser(parseInt(userId), search, isArchive, containerStatus, departurePortId).subscribe(res => {
      for (let i = 0 ; i < res.data.length ; i++) {
        let toBeReplaced = 'C:\\inetpub\\wwwroot\\AmdWeb\\';
        if (res.data[i].image.includes(toBeReplaced)) {
          res.data[i].image = res.data[i].image.toString().replace(toBeReplaced, environment.domain);
        }
      }
      this.containers = res.data;
      this.spinner.hide();
    }, err => {
      this.spinner.hide();
    });
  }

  LoadLookups() {
    this.lookupService.GetAllLookups().subscribe(res => {
      let portL = res.data.filter(x => x.lookupId == 2);
      let destL = res.data.filter(x => x.lookupId == 5);
      let scL = res.data.filter(x => x.lookupId == 6);
      for (let i = 0 ; i < portL.length ; i++) {
        this.depaturePortList.push({label: portL[i].name, value: portL[i].id});
      }
      for (let i = 0 ; i < destL.length ; i++) {
        this.destinationList.push({label: destL[i].name, value: destL[i].id});
      }
      for (let i = 0 ; i < scL.length ; i++) {
        this.shippingCompanyList.push({label: scL[i].name, value: scL[i].id});
      }
    }, err => {
    });
  }

  LoadAutos(search = "", showPinner = true, isArchive = this.showArchive, carStatus = 0, loadPortId = 0) {
    const userId = localStorage.getItem('userId');
    this.autoService.getAllByUser(parseInt(userId), search, isArchive, carStatus, loadPortId).subscribe(res => {
      for (let i = 0 ; i < res.data.length ; i++) {
        this.autoList.push({label: (res.data[i].vinNo), value: res.data[i].id});
      }
    }, err => {
    });
  }

  filterGlobal(evt) {
    this.LoadContainers(evt, false);
  }

  handleToggle(evt) {
    this.selectedContainers = [];
    if (evt && evt.checked) {
      this.LoadContainers("", true, 1);
    } else {
      this.LoadContainers("", true, 0);
    }
  }

  openNew() {
    this.model = new Container();
    this.model.creationUserId = parseInt(localStorage.getItem('userId'));
    this.model.status = 1;
    this.showDialog = true;
    this.disableSave = true;
  }

  deleteRows() {
    this.translate.get('areyousureyouwanttodeletetheselectedrecords?').subscribe(tr => {
      this.confirmationService.confirm({
        message: tr,
        accept: () => {
          this.containerService.Delete(this.selectedContainers).subscribe(res => {
            if (res && res.status == StatusType.Success) {
              this.containers = res.data;
              this.selectedContainers = [];
              this.LoadContainers("", false);
              this.LoadSideMenu();
              this.translate.get('deletedsuccessfully').subscribe(trns => {
                this.toastr.success('', trns);
              });
            } else if ((res.status == StatusType.Failed) && (res.errors != null) && (res.errors.length > 0)) {
              for (let i = 0 ; i < res.errors.length ; i++) {
                this.translate.get(res.errors[i]).subscribe(trnsl => {
                  this.toastr.error('', trnsl);
                });
              }
            }
          }, err => {
          });
        }
      });
    });
  }

  deleteImages() {
    this.translate.get('areyousureyouwanttodeletetheimagesoftheserecords?').subscribe(tr => {
      this.confirmationService.confirm({
        message: tr,
        accept: () => {
          this.containerImagesService.DeleteContainersImages(this.selectedContainers).subscribe(res => {
            if (res && res.status == StatusType.Success) {
              this.selectedContainers = [];
              this.LoadContainers("", false);
              this.LoadSideMenu();
              this.translate.get(['imagesdeletedsuccessfully']).subscribe(trns => {
                this.toastr.success('', trns['imagesdeletedsuccessfully']);
              });
            }
          }, err => {
          });
        }
      });
    });
  }

  onRowClick(row) {
    this.router.navigate(['/container/' + row.id]);
  }

  editRow(row) {
    this.clonedModel = Object.assign({}, row);
    this.model = this.clonedModel;
    this.model.departureDate = this.model.departureDate != null ? new Date(this.model.departureDate) : null;
    this.model.arrivalDate = this.model.arrivalDate != null ? new Date(this.model.arrivalDate) : null;
    this.showDialog = true;
    this.validationCheck();
  }

  archive(row) {
    row.isArchive = (row.isArchive == 1) ? 0 : 1;
    this.model = row;
    this.model.departureDate = this.model.departureDate != null ? new Date(this.model.departureDate) : null;
    this.model.arrivalDate = this.model.arrivalDate != null ? new Date(this.model.arrivalDate) : null;
    this.translate.get(['archivedsuccessfully', 'unarchivedsuccessfully']).subscribe(res => {
      this.saveContainer(false, ((row.isArchive == 1) ? res['archivedsuccessfully']: res['unarchivedsuccessfully']));
    });
  }

  onRowLinkClick(item) {
    this.router.navigate(['/auto/' + item.value]);
  }

  saveContainer(showToast = true, toastMessage = "") {
    this.spinner.show();
    this.containerService.SaveContainer(this.model).subscribe(res => {
      let emptyAttachments = (this.fileInput.files.length < 1) && (this.files.length < 1);
      if (this.files.length < 1) {
        this.spinner.hide();
      }
      if (res && res.status == StatusType.Success) {
        this.LoadContainers("", true, this.showArchive);
        this.LoadSideMenu();
        this.showDialog = false;
        if (showToast && emptyAttachments) {
          this.translate.get(['savedsuccessfully', 'updatedsuccessfully']).subscribe(trns => {
            this.toastr.success('', ((this.model.id < 1) || (this.model.id == null) || (this.model.id == undefined)) ? trns['savedsuccessfully'] : trns['updatedsuccessfully']);
          });
        } else if (emptyAttachments) {
          this.translate.get([toastMessage]).subscribe(trns => {
            this.toastr.success('', trns[toastMessage]);
          });
        } else {
          let containerId = ((this.model.id < 1) || (this.model.id == null) || (this.model.id == undefined)) ? res.data[0].id : this.model.id;
          this.UploadHandler(showToast, toastMessage, containerId);
        }
      } else {
        this.spinner.hide();
      }
    }, err => {
      this.spinner.hide();
    });
  }

  LoadSideMenu() {
    let isArchive = ((<any>this.showArchive == true) || (this.showArchive == 1)) ? 1 : 0;
    let search = (this.containerService.search != null) ? this.containerService.search : "";
    const userId = localStorage.getItem('userId');
    this.containerService.GetSideMenuByUser(parseInt(userId), search, isArchive).subscribe(res => {
      if (res) {
        this.sideMenuList = [];
        this.sideMenuList.push({label: 'All', awaitingload: res.all.awaitingload, departured: res.all.departured, arrived: res.all.arrived});
        for (let i = 0 ; i < res.filteredContainers.length ; i++) {
          this.sideMenuList.push({
            label: res.filteredContainers[i].departurePort,
            departurePortId: res.filteredContainers[i].departurePortId,
            awaitingload: res.filteredContainers[i].awaitingload,
            departured: res.filteredContainers[i].departured,
            arrived: res.filteredContainers[i].arrived
          });
        }
      }
    }, err => {
    });
  }

  hideDialog() {
    this.showDialog = false;
  }

  onSideItemClick(item, status) {
    if (item != null) {
      if (item.label == 'All') {
        this.LoadContainers('', true, this.showArchive, status, 0);
      } else {
        this.LoadContainers('', true, this.showArchive, status, item.departurePortId);
      }
    } else {
      this.LoadContainers('', true, this.showArchive, 0, 0);
    }
  }

  onFileSelect(event) {
    this.files = event.files;
    if (this.files.length > 0) {
      this.formData = new FormData();
      this.formData.delete("files");
      Array.from(this.files).forEach(file => {
        this.formData.append("files", file, file.name);
      });
    }
  }

  onUploadCancel() {
    this.files = [];
    this.formData = new FormData();
    this.fileInput.files = [];
  }

  UploadHandler(showToast, toastMessage, containerId) {
    const userId = localStorage.getItem('userId');
    this.uploadService.uploadFile(this.formData, 0, userId, 2, containerId).subscribe(res => {
      this.spinner.hide();
      this.onUploadCancel();
      if (showToast) {
        this.translate.get(['savedsuccessfully', 'updatedsuccessfully']).subscribe(trns => {
          this.toastr.success('', ((this.model.id < 1) || (this.model.id == null) || (this.model.id == undefined)) ? trns['savedsuccessfully'] : trns['updatedsuccessfully']);
        });
      } else {
        this.translate.get([toastMessage]).subscribe(trns => {
          this.toastr.success('', trns[toastMessage]);
        });
      }
    }, err => {
      this.spinner.hide();
    });
  }

  validationCheck() {
    if (((this.model.shippingCompanyId == null) || (this.model.shippingCompanyId == 0))
    || ((this.model.serialNumber == null) || (this.model.serialNumber == ''))
    || ((this.model.bookNo == null) || (this.model.bookNo == ''))
    || ((this.model.departurePortId == null) || (this.model.departurePortId == 0))
    || ((this.model.destinationId == null) || (this.model.destinationId == 0))) {
      this.disableSave = true;
    } else {
      this.disableSave = false;
    }
  }

  ngOnDestroy() {
    if (this.router && this.router.url && this.router.url != null && this.router.url != undefined && this.router.url != '' && this.router.url.includes('container')) {
    } else {
      this.containerService.search = null;
    }
  }

}
