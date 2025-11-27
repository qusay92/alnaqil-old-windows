import { ResourcesService } from './../../services/resources.service';
import { LoginService } from 'app/services/login.service';
import { Auto, StatusType } from './../../models/models';
import { AutoService } from './../services/auto.service';
import { Component, OnInit, ViewChild, OnDestroy } from '@angular/core';
import { Table } from 'primeng/table';
import { NgxSpinnerService } from "ngx-spinner";
import { ConfirmationService, SelectItem } from 'primeng/api';
import { ToastrService } from 'ngx-toastr';
import { Router } from '@angular/router';
import { FileUpload } from 'primeng/fileupload';
import { UploadService } from '../services/upload.service';
import { environment } from 'environments/environment';
import { BaseComponent } from '../base/base.component';
import { TranslateService } from '@ngx-translate/core';
import { AutoImagesService } from '../services/auto-images.service';

@Component({
  selector: 'app-autos',
  templateUrl: './autos.component.html',
  styleUrls: ['./autos.component.scss']
})
export class AutosComponent extends BaseComponent implements OnInit, OnDestroy {

  autos: any[];

  cols: any[];
  selectedAutos: any[];

  @ViewChild('dt') table: Table;

  showDialog = false;

  carTypeList: SelectItem[] = [
    {label: 'select...', value: null},
    {label: 'Car', value: 1},
    {label: 'Van', value: 2},
  ];

  displayStatusList: SelectItem[] = [
    {label: 'select...', value: null},
    {label: 'Private', value: 1},
    {label: 'Public', value: 2}
  ];

  paperStatusList: SelectItem[] = [
    {label: 'select...', value: null},
    {label: 'Ready', value: 1},
    {label: 'Not Ready', value: 2}
  ];

  carStatusList: SelectItem[] = [
    {label: 'select...', value: null},
    {label: 'Bought New', value: 1},
    {label: 'Awaiting Load', value: 2},
    {label: 'Loaded', value: 3}
  ];

  modelList: SelectItem[] = [
    {value: '2060', label: '2060'},
    {value: '2059', label: '2059'},
    {value: '2058', label: '2058'},
    {value: '2057', label: '2057'},
    {value: '2056', label: '2056'},
    {value: '2055', label: '2055'},
    {value: '2054', label: '2054'},
    {value: '2053', label: '2053'},
    {value: '2052', label: '2052'},
    {value: '2051', label: '2051'},
    {value: '2050', label: '2050'},
    {value: '2049', label: '2049'},
    {value: '2048', label: '2048'},
    {value: '2047', label: '2047'},
    {value: '2046', label: '2046'},
    {value: '2045', label: '2045'},
    {value: '2044', label: '2044'},
    {value: '2043', label: '2043'},
    {value: '2042', label: '2042'},
    {value: '2041', label: '2041'},
    {value: '2040', label: '2040'},
    {value: '2039', label: '2039'},
    {value: '2038', label: '2038'},
    {value: '2037', label: '2037'},
    {value: '2036', label: '2036'},
    {value: '2035', label: '2035'},
    {value: '2034', label: '2034'},
    {value: '2033', label: '2033'},
    {value: '2032', label: '2032'},
    {value: '2031', label: '2031'},
    {value: '2030', label: '2030'},
    {value: '2029', label: '2029'},
    {value: '2028', label: '2028'},
    {value: '2027', label: '2027'},
    {value: '2026', label: '2026'},
    {value: '2025', label: '2025'},
    {value: '2024', label: '2024'},
    {value: '2023', label: '2023'},
    {value: '2022', label: '2022'},
    {value: '2021', label: '2021'},
    {value: '2020', label: '2020'},
    {value: '2019', label: '2019'},
    {value: '2018', label: '2018'},
    {value: '2017', label: '2017'},
    {value: '2016', label: '2016'},
    {value: '2015', label: '2015'},
    {value: '2014', label: '2014'},
    {value: '2013', label: '2013'},
    {value: '2012', label: '2012'},
    {value: '2011', label: '2011'},
    {value: '2010', label: '2010'},
    {value: '2009', label: '2009'},
    {value: '2008', label: '2008'},
    {value: '2007', label: '2007'},
    {value: '2006', label: '2006'},
    {value: '2005', label: '2005'},
    {value: '2004', label: '2004'},
    {value: '2003', label: '2003'},
    {value: '2002', label: '2002'},
    {value: '2001', label: '2001'},
    {value: '2000', label: '2000'},
    {value: '1999', label: '1999'},
    {value: '1998', label: '1998'},
    {value: '1997', label: '1997'},
    {value: '1996', label: '1996'},
    {value: '1995', label: '1995'},
    {value: '1994', label: '1994'},
    {value: '1993', label: '1993'},
    {value: '1992', label: '1992'},
    {value: '1991', label: '1991'},
    {value: '1990', label: '1990'},
    {value: '1989', label: '1989'},
    {value: '1988', label: '1988'},
    {value: '1987', label: '1987'},
    {value: '1986', label: '1986'},
    {value: '1985', label: '1985'},
    {value: '1984', label: '1984'},
    {value: '1983', label: '1983'},
    {value: '1982', label: '1982'},
    {value: '1981', label: '1981'},
    {value: '1980', label: '1980'},
    {value: '1979', label: '1979'},
    {value: '1978', label: '1978'},
    {value: '1977', label: '1977'},
    {value: '1976', label: '1976'},
    {value: '1975', label: '1975'},
    {value: '1974', label: '1974'},
    {value: '1973', label: '1973'},
    {value: '1972', label: '1972'},
    {value: '1971', label: '1971'},
    {value: '1970', label: '1970'}
  ]

  colorList: SelectItem[] = [
    {value: 'Black', label: 'Black'},
    {value: 'Black', label: 'Black Metallic'},
    {value: 'Blue', label: 'Blue'},
    {value: 'Blue (Light)', label: 'Blue (Light)'},
    {value: 'Blue (Mid)', label: 'Blue (Mid)'},
    {value: 'Blue (Dark)', label: 'Blue (Dark)'},
    {value: 'Brown', label: 'Brown'},
    {value: 'Brown (Light)', label: 'Brown (Light)'},
    {value: 'Brown (Mid)', label: 'Brown (Mid)'},
    {value: 'Brown (Dark)', label: 'Brown (Dark)'},
    {value: 'Gold', label: 'Gold'},
    {value: 'Green', label: 'Green'},
    {value: 'Green (Light)', label: 'Green (Light)'},
    {value: 'Green (Mid)', label: 'Green (Mid)'},
    {value: 'Green (Dark)', label: 'Green (Dark)'},
    {value: 'Grey', label: 'Grey'},
    {value: 'Grey (Light)', label: 'Grey (Light)'},
    {value: 'Grey (Mid)', label: 'Grey (Mid)'},
    {value: 'Grey (Dark)', label: 'Grey (Dark)'},
    {value: 'Orange', label: 'Orange'},
    {value: 'Pearl', label: 'Pearl'},
    {value: 'Pink', label: 'Pink'},
    {value: 'Red', label: 'Red'},
    {value: 'Red (Light)', label: 'Red (Light)'},
    {value: 'Red (Mid)', label: 'Red (Mid)'},
    {value: 'Red (Dark)', label: 'Red (Dark)'},
    {value: 'Silver', label: 'Silver'},
    {value: 'Tan', label: 'Tan'},
    {value: 'Teal', label: 'Teal'},
    {value: 'Turquois', label: 'Turquois'},
    {value: 'Umber', label: 'Umber'},
    {value: 'Violet', label: 'Violet'},
    {value: 'White', label: 'White'},
    {value: 'White Metallic', label: 'White Metallic'},
    {value: 'Yellow', label: 'Yellow'}
  ]

  brandList: SelectItem[] = [{label: 'select...', value: null}];
  buyerList: SelectItem[] = [{label: 'select...', value: null}];
  auctionList: SelectItem[] = [{label: 'select...', value: null}];
  buyAccountList: SelectItem[] = [{label: 'select...', value: null}];
  cityList: SelectItem[] = [{label: 'select...', value: null}];
  loadPortList: SelectItem[] = [{label: 'select...', value: null}];
  destinationList: SelectItem[] = [{label: 'select...', value: null}];

  model: Auto = new Auto();
  clonedModel: Auto = new Auto();

  showArchive = 0;
  
  visibleSidebar;

  sideMenuList: any[] = [];

  @ViewChild('fileInput') fileInput: FileUpload;
  files: File[] = [];

  formData = new FormData();

  disableSave = true;

  constructor(private confirmationService: ConfirmationService,
    public autoService: AutoService,
    private autoImageService: AutoImagesService,
    private uploadService: UploadService,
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
    this.TranslateVariables();
    this.InitializeModel();
    this.LoadAutos();
    this.InitCols();
    this.LoadLookups();
    this.LoadClients();
    this.LoadSideMenu();
  }

  TranslateVariables() {
    this.translate.get(['select...', 'ready', 'notready', 'boughtnew', 'awaitingload', 'loaded', 'private', 'public']).subscribe(res => {
      this.brandList = [{label: res['select...'], value: null}];
      this.buyerList = [{label: res['select...'], value: null}];
      this.auctionList = [{label: res['select...'], value: null}];
      this.buyAccountList = [{label: res['select...'], value: null}];
      this.cityList = [{label: res['select...'], value: null}];
      this.loadPortList = [{label: res['select...'], value: null}];
      this.destinationList = [{label: res['select...'], value: null}];
      this.paperStatusList = [
        {label: res['select...'], value: null},
        {label: res['ready'], value: 1},
        {label: res['notready'], value: 2}
      ];
    
      this.carStatusList = [
        {label: res['select...'], value: null},
        {label: res['boughtnew'], value: 1},
        {label: res['awaitingload'], value: 2},
        {label: res['loaded'], value: 3}
      ];

      this.displayStatusList = [
        {label: res['select...'], value: null},
        {label: res['private'], value: 1},
        {label: res['public'], value: 2}
      ];

      this.modelList.push({label: res['select...'].name, value: null});
      this.colorList.push({label: res['select...'].name, value: null});
    });
  }

  InitializeModel() {
    this.model.id = 0;
    this.model.creationUserId = parseInt(localStorage.getItem('userId'));
    this.model.creationDate = null;
    this.model.modificationUserId = null;
    this.model.modificationDate = null;
    this.model.description = null;
    this.model.destinationId = 0;
    this.model.displayStatus = 0;
    this.model.engine = null;
    this.model.loadPortId = 0;
    this.model.name = null;
    this.model.type = 0;
    this.model.vinNo = null;
    this.model.remainingPayment = 0;
    this.model.paperStatus = 0;
    this.model.model = null;
    this.model.lot = null;
    this.model.color = null;
    this.model.cityId = 0;
    this.model.carStatus = 0;
    this.model.carName = null;
    this.model.buyingAccountId = null;
    this.model.buyerId = 0;
    this.model.buyDate = new Date();
    this.model.brandId = 0;
    this.model.auctionId = 0;
    this.model.arrivalDate = new Date();
    this.model.containerId = null;
    this.model.isArchive = 0;
  }

  LoadAutos(search = "", showPinner = true, isArchive = this.showArchive, carStatus = 0, loadPortId = 0) {
    isArchive = ((<any>isArchive == true) || (isArchive == 1)) ? 1 : 0;
    search = (this.autoService.search != null) ? this.autoService.search : search;
    if (showPinner) {
      this.spinner.show();
    }
    const userId = localStorage.getItem('userId');
    this.autoService.getAllByUser(parseInt(userId), search, isArchive, carStatus, loadPortId).subscribe(res => {
      for (let i = 0 ; i < res.data.length ; i++) {
        let toBeReplaced = 'C:\\inetpub\\wwwroot\\AmdWeb\\';
        if (res.data[i].image.includes(toBeReplaced)) {
          res.data[i].image = res.data[i].image.toString().replace(toBeReplaced, environment.domain);
        }
      }
      this.autos = res.data;
      this.spinner.hide();
    }, err => {
      this.spinner.hide();
    });
  }

  InitCols() {
    this.cols = [
      { field: 'id', header: 'Id', hidden: true },
      { field: 'image', header: 'image', imageColumn: true },
      { field: 'carStr', header: 'type' },
      { field: 'vinNo', header: 'vinno' },
      { field: 'lot', header: 'lot' },
      { field: 'containerSerial', header: 'container' },
      { field: 'buyerName', header: 'buyer' },
      { field: 'paperStatusStr', header: 'paperstatus' },
      { field: 'carStatusStr', header: 'carstatus' },
      { field: 'buyDate', header: 'buydate', dateColumn: true },
      { field: 'arrivalDate', header: 'arrivaldate', dateColumn: true },
      { field: 'loadPortName', header: 'loadport' },
      { field: 'destinationName', header: 'destination' }
    ];
  }

  LoadLookups() {
    this.autoService.GetAllLookups().subscribe(res => {
      let brandL = res.data.filter(x => x.lookupId == 1);
      let portL = res.data.filter(x => x.lookupId == 2);
      let aucL = res.data.filter(x => x.lookupId == 3);
      let citL = res.data.filter(x => x.lookupId == 4);
      let destL = res.data.filter(x => x.lookupId == 5);
      let baL = res.data.filter(x => x.lookupId == 7);
      for (let i = 0 ; i < brandL.length ; i++) {
        this.brandList.push({label: brandL[i].name, value: brandL[i].id});
      }
      for (let i = 0 ; i < portL.length ; i++) {
        this.loadPortList.push({label: portL[i].name, value: portL[i].id});
      }
      for (let i = 0 ; i < aucL.length ; i++) {
        this.auctionList.push({label: aucL[i].name, value: aucL[i].id});
      }
      for (let i = 0 ; i < citL.length ; i++) {
        this.cityList.push({label: citL[i].name, value: citL[i].id});
      }
      for (let i = 0 ; i < destL.length ; i++) {
        this.destinationList.push({label: destL[i].name, value: destL[i].id});
      }
      for (let i = 0 ; i < baL.length ; i++) {
        this.buyAccountList.push({label: baL[i].name, value: baL[i].id});
      }
    }, err => {
    });
  }

  LoadClients() {
    this.autoService.GetClients().subscribe(res => {
      if (res && res.status == StatusType.Success) {
        for (let i = 0 ; i < res.data.length ; i++) {
          this.buyerList.push({label: res.data[i].name, value: res.data[i].id});
        }
      }
    }, err => {
    });
  }

  filterGlobal(evt) {
    this.LoadAutos(evt, false);
  }

  archive(row) {
    row.isArchive = (row.isArchive == 1) ? 0 : 1;
    this.model = row;
    this.model.buyDate = new Date(this.model.buyDate);
    this.model.arrivalDate = this.model.arrivalDate != null ? new Date(this.model.arrivalDate) : null;
    this.translate.get(['archivedsuccessfully', 'unarchivedsuccessfully']).subscribe(res => {
      this.saveAuto(false, ((row.isArchive == 1) ? res['archivedsuccessfully']: res['unarchivedsuccessfully']));
    });
  }

  editRow(row) {
    this.clonedModel = Object.assign({}, row);
    this.model = this.clonedModel;
    this.model.buyDate = new Date(this.model.buyDate);
    this.model.arrivalDate = this.model.arrivalDate != null ? new Date(this.model.arrivalDate) : null;
    this.showDialog = true;
    this.validationCheck();
  }

  deleteRows() {
    this.translate.get('areyousureyouwanttodeletetheselectedrecords?').subscribe(tr => {
      this.confirmationService.confirm({
        message: tr,
        accept: () => {
          this.autoService.Delete(this.selectedAutos).subscribe(res => {
            if (res && res.status == StatusType.Success) {
              this.autos = res.data;
              this.selectedAutos = [];
              this.LoadAutos("", false);
              this.LoadSideMenu();
              this.translate.get(['deletedsuccessfully']).subscribe(trns => {
                this.toastr.success('', trns['deletedsuccessfully']);
              });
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
          this.autoImageService.DeleteAutosImages(this.selectedAutos).subscribe(res => {
            if (res && res.status == StatusType.Success) {
              this.selectedAutos = [];
              this.LoadAutos("", false);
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

  openNew() {
    this.model = new Auto();
    this.model.creationUserId = parseInt(localStorage.getItem('userId'));
    this.model.containerId = null;
    this.model.buyDate = new Date();
    this.showDialog = true;
    this.disableSave = true;
  }

  hideDialog() {
    this.showDialog = false;
  }

  saveAuto(showToast = true, toastMessage = "") {
    this.spinner.show();
    this.autoService.SaveAuto(this.model).subscribe(res => {
      let emptyAttachments = (this.fileInput.files.length < 1) && (this.files.length < 1);
      if (this.files.length < 1) {
        this.spinner.hide();
      }
      if (res && res.status == StatusType.Success) {
        this.LoadAutos("", true, this.showArchive);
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
          let autoId = ((this.model.id < 1) || (this.model.id == null) || (this.model.id == undefined)) ? res.data[0].id : this.model.id;
          this.UploadHandler(showToast, toastMessage, autoId);
        }
      } else {
        this.spinner.hide();
        if (res && res.status == StatusType.Failed && res.errors != null && res.errors.length > 0) {
          for (let i = 0 ; i < res.errors.length ; i++) {
            this.translate.get([res.errors[i]]).subscribe(trns => {
              this.toastr.error('', trns[res.errors[i]]);
            });
          }
        }
      }
    }, err => {
      this.spinner.hide();
    });
  }

  LoadSideMenu() {
    let isArchive = ((<any>this.showArchive == true) || (this.showArchive == 1)) ? 1 : 0;
    let search = (this.autoService.search != null) ? this.autoService.search : "";
    const userId = localStorage.getItem('userId');
    this.autoService.GetSideMenuByUser(parseInt(userId), search, isArchive).subscribe(res => {
      if (res) {
        this.sideMenuList = [];
        this.sideMenuList.push({label: 'All', boughtNew: res.all.boughtNew, loaded: res.all.loaded, arrived: res.all.arrived});
        for (let i = 0 ; i < res.filteredAutos.length ; i++) {
          this.sideMenuList.push({
            label: res.filteredAutos[i].loadPort,
            loadPortId: res.filteredAutos[i].loadPortId,
            boughtNew: res.filteredAutos[i].boughtNew,
            loaded: res.filteredAutos[i].loaded,
            arrived: res.filteredAutos[i].arrived
          });
        }
      }
    }, err => {
    });
  }

  handleToggle(evt) {
    this.selectedAutos = [];
    if (evt && evt.checked) {
      this.LoadAutos("", true, 1);
      this.LoadSideMenu();
    } else {
      this.LoadAutos("", true, 0);
      this.LoadSideMenu();
    }
  }

  onRowClick(row) {
    this.router.navigate(['/auto/' + row.id]);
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

  UploadHandler(showToast, toastMessage, autoId) {
    const userId = localStorage.getItem('userId');
    this.uploadService.uploadFile(this.formData, autoId, userId, 1, 0).subscribe(res => {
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

  onSideItemClick(item, status) {
    if (item != null) {
      if (item.label == 'All') {
        this.LoadAutos('', true, this.showArchive, status, 0);
      } else {
        this.LoadAutos('', true, this.showArchive, status, item.loadPortId);
      }
    } else {
      this.LoadAutos('', true, this.showArchive, 0, 0);
    }
  }

  validationCheck() {
    if (((this.model.name == null) || (this.model.name == ''))
    || this.model.model == ''
    || ((this.model.brandId == null) || (this.model.brandId == 0))
    || this.model.color == ''
    || this.model.engine == ''
    || ((this.model.displayStatus == null) || (this.model.displayStatus == 0))
    || (this.model.buyDate == null)
    || this.model.vinNo == ''
    || this.model.lot == ''
    || ((this.model.buyerId == null) || (this.model.buyerId == 0))
    || ((this.model.auctionId == null) || (this.model.auctionId == 0))
    || ((this.model.cityId == null) || (this.model.cityId == 0))
    || ((this.model.loadPortId == null) || (this.model.loadPortId == 0))
    || ((this.model.destinationId == null) || (this.model.destinationId == 0))
    || ((this.model.paperStatus == null) || (this.model.paperStatus == 0))
    || ((this.model.model == null) || (this.model.model == ''))) {
      this.disableSave = true;
    } else {
      this.disableSave = false;
    }
  }

  ngOnDestroy() {
    if (this.router && this.router.url && this.router.url != null && this.router.url != undefined && this.router.url != '' && this.router.url.includes('auto')) {
    } else {
      this.autoService.search = null;
    }
  }

}
