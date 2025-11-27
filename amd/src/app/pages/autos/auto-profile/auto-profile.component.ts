import { PaymentService } from './../../services/payment.service';
import { Auto, Payment, PaymentDetails, PaymentType, StatusType } from './../../../models/models';
import { AutoService } from './../../services/auto.service';
import { ActivatedRoute, Router } from '@angular/router';
import { Component, OnInit, ViewChild, OnDestroy } from '@angular/core';
import { NgxSpinnerService } from 'ngx-spinner';
import { ConfirmationService, MessageService, SelectItem } from 'primeng/api';
import { ToastrService } from 'ngx-toastr';
import { Table } from 'primeng/table';
import { AutoImagesService } from 'app/pages/services/auto-images.service';
import { DomSanitizer, SafeUrl } from '@angular/platform-browser';
import { environment } from 'environments/environment';
import { LoginService } from 'app/services/login.service';
import { BaseComponent } from 'app/pages/base/base.component';
import { ResourcesService } from 'app/services/resources.service';
import { TranslateService } from '@ngx-translate/core';
import { Galleria } from 'primeng/galleria';
import { ScriptService } from 'app/services/script.service';
import pdfMakeUnicode from 'pdfmake-unicode';
import { DatePipe } from '@angular/common';
declare let pdfMake: any;

@Component({
  selector: 'app-auto-profile',
  templateUrl: './auto-profile.component.html',
  styleUrls: ['./auto-profile.component.scss']
})
export class AutoProfileComponent extends BaseComponent implements OnInit, OnDestroy {

  @ViewChild('dt') table: Table;

  autoId: number;
  cardTitle = '';
  auto: any;

  images: any[] = [];

  responsiveOptions: any[] = [
      {
          breakpoint: '1024px',
          numVisible: 5
      },
      {
          breakpoint: '768px',
          numVisible: 3
      },
      {
          breakpoint: '560px',
          numVisible: 1
      }
  ];

  @ViewChild('galleria') galleria: Galleria;
  
  activeIndex: number = 0;
  showThumbnails: boolean;
  fullscreen: boolean = false;
  onFullScreenListener: any;

  paymentType = 0;

  paymentDetails: any;
  cols: any[];
  selectedPayments: any[];
  showDialog = false;
  paymentDetailsmodel: PaymentDetails = new PaymentDetails();
  clonedPaymentDetailsmodel: PaymentDetails = new PaymentDetails();
  paymentmodel: Payment = new Payment();

  totalAmount = 0;
  totalPayed = 0;
  required = 0;

  disableSave = true;

  creditList: SelectItem[] = [{label: 'select...', value: null}];
  debitList: SelectItem[] = [{label: 'select...', value: null}];

  paymentTypes: SelectItem[] = [{label: 'select...', value: null}];

  constructor(private autoService: AutoService,
    private scriptService: ScriptService,
    private autoImageService: AutoImagesService,
    private spinner: NgxSpinnerService,
    private messageService: MessageService,
    public datepipe: DatePipe,
    private toastr: ToastrService,
    private router: Router,
    private activatedRoute: ActivatedRoute,
    private paymentService: PaymentService,
    private confirmationService: ConfirmationService,
    public translate: TranslateService,
    loginService: LoginService,
    resource: ResourcesService) {
      super(loginService, translate, resource);
      this.autoId = parseInt(this.activatedRoute.snapshot.params['id']);
      this.PermissionCheck();
      this.scriptService.load('pdfMake', 'vfsFonts');
    }

  ngOnInit() {
    this.TranslateVariables();
    this.InitializeModel();
    this.GetAutoById();
    this.InitCols();
    this.LoadLookups();
    this.bindDocumentListeners();
  }

  TranslateVariables() {
    this.translate.get(['select...', 'purchaseprice', 'seafreight', 'innerfreight', 'fees', 'purchaseorder', 'commission', 'customsclearance', 'storagefees', 'other']).subscribe(res => {
      this.paymentTypes = [
        {label: res['select...'], value: null},
        {label: res['purchaseprice'], value: 1},
        {label: res['seafreight'], value: 2},
        {label: res['innerfreight'], value: 3},
        {label: res['fees'], value: 4},
        {label: res['purchaseorder'], value: 5},
        {label: res['customsclearance'], value: 7},
        {label: res['storagefees'], value: 8},
        {label: res['other'], value: 9}
      ];
    });
  }

  InitializeModel() {
    this.paymentDetailsmodel.id = 0;
    this.paymentDetailsmodel.cashType = 0;
    this.paymentDetailsmodel.buyType = 0;
    this.paymentDetailsmodel.notes = null;
    this.paymentDetailsmodel.payDate = new Date();
    this.paymentDetailsmodel.amount = 0;
    this.paymentDetailsmodel.paymentId = 0;
    this.paymentmodel.id = 0;
    this.paymentmodel.paymentType = this.paymentType;
    this.paymentmodel.totalAmount = 0;
    this.paymentmodel.autoId = this.autoId;
  }

  LoadLookups() {
    this.autoService.GetAllLookups().subscribe(res => {
      let ctL = res.data.filter(x => x.lookupId == 8);
      let dtL = res.data.filter(x => x.lookupId == 9);
      for (let i = 0 ; i < ctL.length ; i++) {
        this.translate.get(ctL[i].name).subscribe(trns => {
          this.creditList.push({label: trns, value: ctL[i].id});
        });
      }
      for (let i = 0 ; i < dtL.length ; i++) {
        this.translate.get(dtL[i].name).subscribe(trns => {
          this.debitList.push({label: trns, value: dtL[i].id});
        });
      }
    }, err => {
    });
  }

  GetAutoById() {
    this.spinner.show();
    this.autoService.GetAutoById(this.autoId).subscribe(res => {
      this.cardTitle = res.data?.brandName + ' ' + res.data?.name + ' ' + res.data?.model;
      this.auto = res.data;
      this.getImages();
    }, err => {
      this.spinner.hide();
    });
  }

  getImages() {
    this.images = [];
    this.autoImageService.getImagesByAuto(this.autoId).subscribe(response => {
      this.spinner.hide();
      if (response && response.status == StatusType.Success && response.data) {
        for (let i = 0 ; i < response.data.length ; i++) {
          let toBeReplaced = 'C:\\inetpub\\wwwroot\\AmdWeb\\';
          if (response.data[i].previewImageSrc.includes(toBeReplaced)) {
            response.data[i].previewImageSrc = response.data[i].previewImageSrc.toString().replace(toBeReplaced, environment.domain);
          }
          if (response.data[i].thumbnailImageSrc.includes(toBeReplaced)) {
            response.data[i].thumbnailImageSrc = response.data[i].thumbnailImageSrc.toString().replace(toBeReplaced, environment.domain);
          }
        }
        this.images = response.data;
      }
    }, err => {
      this.spinner.hide();
    });
  }

  InitCols() {
    this.cols = [
      { field: 'id', header: 'Id', hidden: true },
      { field: 'buyTypeStr', header: 'type' },
      { field: 'notes', header: 'notes' },
      { field: 'payDate', header: 'date', dateColumn: true },
      { field: 'amount', header: 'amount' }
    ];
  }

  GetPayment() {
    this.paymentService.GetPayment(this.autoId, this.paymentType).subscribe(res => {
      if (res && res.status == StatusType.Success && res.data != null) {
        let ttlpayed = 0;
        this.totalAmount = res.data.debitAmount;
        this.paymentDetails = res.data.paymentDetails;
        for (let i = 0 ; i < this.paymentDetails.length ; i++) {
          ttlpayed = this.paymentDetails[i].amount + ttlpayed;
          this.totalAmount = this.paymentDetails[i].debitAmount;
        }
        this.totalPayed = ttlpayed;
        this.required = (this.paymentType == PaymentType.Debit) ? 0 : (this.totalAmount - ttlpayed);
        if (res.data.payment == null || res.data.payment == undefined) {
          this.paymentmodel.id = 0;
          this.paymentmodel.paymentType = this.paymentType;
          this.paymentmodel.totalAmount = 0;
          this.paymentmodel.autoId = this.autoId;
        } else {
          this.paymentmodel = res.data.payment;
        }
      }
    }, err => {
      this.translate.get(err.message).subscribe(trns => {
        this.toastr.error('Error', trns);
      });
    });
  }

  savePaymentDetails() {
    let exccedDebit = this.totalPaymentCheck();
    if (exccedDebit) {
      this.translate.get('totalcreditmustnotexceedtotaldebit').subscribe(res => {
        this.toastr.error('', res);
      });
      
      return;
    }
    this.spinner.show();
    if ((this.paymentmodel.id < 1) || (this.paymentmodel.id == null) || (this.paymentmodel.id == undefined)) {
      this.paymentmodel.creationUserId = parseInt(localStorage.getItem('userId'));
      this.paymentmodel.creationDate = new Date();
      this.paymentmodel.paymentType = this.paymentType;
      this.paymentService.SavePayment(this.paymentmodel).subscribe(res => {
        this.spinner.hide();
        if (res && res.status == StatusType.Success) {
          this.paymentDetailsmodel.paymentId = res.data.id;
          this.paymentService.savePaymentDetails(this.paymentDetailsmodel).subscribe(response => {
            this.spinner.hide();
            if (response && response.status == StatusType.Success) {
              this.GetPayment();
              this.showDialog = false;
              this.translate.get(['updatedsuccessfully', 'savedsuccessfully']).subscribe(trns => {
                this.toastr.success('', (this.paymentDetailsmodel.id > 0) ? trns['updatedsuccessfully'] : trns['savedsuccessfully']);
              });
            }
          }, err => {
            this.spinner.hide();
          });
        }
      }, err => {
        this.spinner.hide();
      });
    } else {
      this.paymentDetailsmodel.paymentId = this.paymentmodel.id;
      this.paymentService.savePaymentDetails(this.paymentDetailsmodel).subscribe(res => {
        this.spinner.hide();
        if (res && res.status == StatusType.Success) {
          this.GetPayment();
          this.showDialog = false;
          this.translate.get(['updatedsuccessfully', 'savedsuccessfully']).subscribe(trns => {
            this.toastr.success('', (this.paymentDetailsmodel.id > 0) ? trns['updatedsuccessfully'] : trns['savedsuccessfully']);
          });
        }
      }, err => {
        this.spinner.hide();
      });
    }
  }

  totalPaymentCheck() {
    let totalCredit = 0;
    let originalValue = 0;
    if (this.paymentType == PaymentType.Debit) {
      return false;
    }
    if (this.paymentDetails != null && this.paymentDetails.length > 0) {
      if (this.paymentDetailsmodel.id > 0) {
        originalValue = this.paymentDetails.filter(x => x.id == this.paymentDetailsmodel.id)[0].amount;
        this.paymentDetails.filter(x => x.id == this.paymentDetailsmodel.id)[0].amount = this.paymentDetailsmodel.amount;
        for (let i = 0 ; i < this.paymentDetails.length ; i++) {
          totalCredit = this.paymentDetails[i].amount + totalCredit;
        }
      } else {
        totalCredit = this.paymentDetailsmodel.amount + totalCredit;
        for (let i = 0 ; i < this.paymentDetails.length ; i++) {
          totalCredit = this.paymentDetails[i].amount + totalCredit;
        }
      }
    } else {
      totalCredit = this.paymentDetailsmodel.amount;
    }
    if (totalCredit > this.totalAmount) {
      if (this.paymentDetails != null && this.paymentDetails.length > 0) {
        if (this.paymentDetailsmodel.id > 0) {
          this.paymentDetails.filter(x => x.id == this.paymentDetailsmodel.id)[0].amount = originalValue;
          for (let i = 0 ; i < this.paymentDetails.length ; i++) {
            totalCredit = this.paymentDetails[i].amount + totalCredit;
          }
        } else {
        }
      }
      return true;
    }
    return false;
  }

  addPayment() {
    this.paymentDetailsmodel = new PaymentDetails();
    this.showDialog = true;
    this.disableSave = true;
  }

  editRow(row) {
    this.clonedPaymentDetailsmodel = Object.assign({}, row);
    this.paymentDetailsmodel = this.clonedPaymentDetailsmodel;
    this.paymentDetailsmodel.payDate = new Date(this.paymentDetailsmodel.payDate);
    this.showDialog = true;
    this.validationCheck();
  }

  deleteRows() {
    this.translate.get('areyousureyouwanttodeletetheselectedrecords?').subscribe(trns => {
      this.confirmationService.confirm({
        message: trns,
        accept: () => {
          this.paymentService.Delete(this.selectedPayments).subscribe(res => {
            if (res && res.status == StatusType.Success) {
              this.GetPayment();
              this.selectedPayments = [];
              this.translate.get('deletedsuccessfully').subscribe(trnsl => {
                this.toastr.success('', trnsl);
              });
            }
          }, err => {
          });
        }
      });
    });
  }

  deleteImage(image) {
    if (image && image.id && image.id > 0) {
      this.translate.get('areyousureyouwanttodeletethisimage?').subscribe(tr => {
        this.confirmationService.confirm({
          message: tr,
          accept: () => {
            this.autoImageService.DeleteAutoImage(image.id).subscribe(res => {
              if (res && res.status == StatusType.Success) {
                this.getImages();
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
  }

  deleteAllImages() {
    this.translate.get('areyousureyouwanttodeleteallimages?').subscribe(tr => {
      this.confirmationService.confirm({
        message: tr,
        accept: () => {
          this.autoImageService.DeleteAllImages(this.autoId).subscribe(res => {
            if (res && res.status == StatusType.Success) {
              this.getImages();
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

  galleriaClass() {
    return `custom-galleria ${this.fullscreen ? 'fullscreen' : ''}`;
  }

  onThumbnailButtonClick() {
    this.showThumbnails = !this.showThumbnails;
  }

  fullScreenIcon() {
    return `pi ${this.fullscreen ? 'pi-window-minimize' : 'pi-window-maximize'}`;
  }

  toggleFullScreen() {
    if (this.fullscreen) {
      this.closePreviewFullScreen();
    }
    else {
      this.openPreviewFullScreen();
    }
  }

  onFullScreenChange() {
    this.fullscreen = !this.fullscreen;
  }

  openPreviewFullScreen() {
    let elem = this.galleria.element.nativeElement.querySelector(".p-galleria");
    if (elem.requestFullscreen) {
        elem.requestFullscreen();
    }
    else if (elem['mozRequestFullScreen']) { /* Firefox */
        elem['mozRequestFullScreen']();
    }
    else if (elem['webkitRequestFullscreen']) { /* Chrome, Safari & Opera */
        elem['webkitRequestFullscreen']();
    }
    else if (elem['msRequestFullscreen']) { /* IE/Edge */
        elem['msRequestFullscreen']();
    }
  }

  closePreviewFullScreen() {
    if (document.exitFullscreen) {
        document.exitFullscreen();
    }
    else if (document['mozCancelFullScreen']) {
        document['mozCancelFullScreen']();
    }
    else if (document['webkitExitFullscreen']) {
        document['webkitExitFullscreen']();
    }
    else if (document['msExitFullscreen']) {
        document['msExitFullscreen']();
    }
  }

  bindDocumentListeners() {
    this.onFullScreenListener = this.onFullScreenChange.bind(this);
    document.addEventListener("fullscreenchange", this.onFullScreenListener);
    document.addEventListener("mozfullscreenchange", this.onFullScreenListener);
    document.addEventListener("webkitfullscreenchange", this.onFullScreenListener);
    document.addEventListener("msfullscreenchange", this.onFullScreenListener);
  }

  unbindDocumentListeners() {
    document.removeEventListener("fullscreenchange", this.onFullScreenListener);
    document.removeEventListener("mozfullscreenchange", this.onFullScreenListener);
    document.removeEventListener("webkitfullscreenchange", this.onFullScreenListener);
    document.removeEventListener("msfullscreenchange", this.onFullScreenListener);
    this.onFullScreenListener = null;
  }

  onTabChange(evt) {
    this.selectedPayments = [];
    if (evt.index == 1) {
      this.paymentType = PaymentType.Debit;
      this.GetPayment();
    } else if (evt.index == 2) {
      this.paymentType = PaymentType.Credit;
      this.GetPayment();
    } else {
      this.paymentType = 0;
    }
  }

  hideDialog() {
    this.showDialog = false;
  }

  back() {
    this.router.navigate(['/autos']);
  }

  download() {
    const a = document.createElement('a');
    for (let i = 0 ; i < this.images.length ; i++) {
      a.href = this.images[i].previewImageSrc;
      a.download = this.images[i].title;
      a.click();
    }
  }

  validationCheck() {
    if ((this.paymentDetailsmodel.payDate == null)
    || ((this.paymentDetailsmodel.buyType == null) || (this.paymentDetailsmodel.buyType == 0))) {
      this.disableSave = true;
    } else {
      this.disableSave = false;
    }
  }

  async print() {
    const documentDefinition = await this.getDocumentDefinition();
    pdfMake.createPdf(documentDefinition).open();
  }

  getBase64ImageFromURL(url) {
    return new Promise((resolve, reject) => {
      var img = new Image();
      img.setAttribute("crossOrigin", "anonymous");

      img.onload = () => {
        var canvas = document.createElement("canvas");
        canvas.width = img.width;
        canvas.height = img.height;

        var ctx = canvas.getContext("2d");
        ctx.drawImage(img, 0, 0);

        var dataURL = canvas.toDataURL("image/png");

        resolve(dataURL);
      };

      img.onerror = error => {
        reject(error);
      };

      img.src = url;
    });
  }

  async getDocumentDefinition() {
    return {
      content: [
        {
          text: '',
          bold: true,
          fontSize: 20,
          alignment: 'center',
          margin: [0, 0, 0, 20]
        },
        {
          image: await this.getBase64ImageFromURL("../../../assets/img/color-logo.png"),
          fit: [130,130],
			    absolutePosition: {x: 400, y: 40}
        },
        {
          columns: [
            [{
              text: 'Company : ' + (this.auto.shippingCompany ? this.auto.shippingCompany : 'N/A')
            },
            {
              text: 'Buy Date : ' + this.datepipe.transform(this.auto.buyDate, 'dd/MM/yyyy')
            },
            {
              text: 'Buyer name : ' + this.auto.buyerUsername
            },
            {
              text: 'Car : ' + this.auto?.brandName + ' ' + this.auto?.name + ' ' + this.auto?.model
            },
            {
              text: 'Vin# : ' + this.auto.vinNo,
            }
            ],
            [
              // this.getProfilePicObject()
            ]
          ]
        },
          { text: (this.paymentType == PaymentType.Debit) ? 'Debit' : 'Credit', style: 'header' },
          this.tabless(),
        {
          text: 'Summary',
          style: 'header'
        },
        {
          style: 'tableExample',
          table: {
            widths: [200, '*', 200, '*'],
            body: this.getInvoiceFooter()
          }
        },
      ],
        styles: {
          header: {
            fontSize: 18,
            bold: true,
            margin: [0, 20, 0, 10],
            decoration: 'underline'
          },
          name: {
            fontSize: 16,
            bold: true
          },
          jobTitle: {
            fontSize: 14,
            bold: true,
            italics: true
          },
          sign: {
            margin: [0, 50, 0, 10],
            alignment: 'right',
            italics: true
          },
          tableHeader: {
            bold: true,
          }
        }
    };
  }

  getInvoiceFooter() {
    if (this.paymentType == PaymentType.Debit) {
      return [
        ['Total amount', this.totalAmount],
      ];
    } else {
      return [
        ['Total amount', this.totalAmount],
        ['Total payed', this.totalPayed],
        ['Required', this.required]
      ];
    }
  }

  tabless() {
    return {
      table: {
          widths: [100, '*', 200, '*'],
          headerRows: 1,
          body: this.getPaymentDetailsAsTable()
      }
    };
  }

  getPaymentDetailsAsTable() {
    var body = [];
    let columns = ['buyTypeStr', 'payDate', 'amount'];
    let columnsDisplayed = ['Type', 'Date', 'Amount'];
    body.push(columnsDisplayed);

    this.paymentDetails.forEach(row => {
      var dataRow = [];

      columns.forEach(column => {
        if (column == 'payDate') {
          dataRow.push(this.datepipe.transform(row[column], 'dd/MM/yyyy'));
        } else if (column == 'buyTypeStr') {
        switch (row[column]) {
          case 'purchaseprice':
            dataRow.push('Purchase price');
            break;
          case 'seafreight':
            dataRow.push('Sea freight');
            break;
          case 'innerfreight':
            dataRow.push('Inner freight');
            break;
          case 'fees':
            dataRow.push('Fees');
            break;
          case 'purchaseorder':
            dataRow.push('Purchase order');
            break;
          case 'customsclearance':
            dataRow.push('Customs clearance');
            break;
          case 'storagefees':
            dataRow.push('Storage fees');
            break;
          case 'other':
            dataRow.push('Other');
            break;
          default:
            dataRow.push(row[column]);
            break;
        }
        } else {
          dataRow.push(row[column]);
        }
      })

      body.push(dataRow);
    });

    return body;
  }

  getProfilePicObject() {
    return {
      image: 'https://global-uploads.webflow.com/5e157547d6f791d34ea4e2bf/6087f2b060c7a92408bac811_logo.svg',
      // image: '../../',
      width: 75,
      alignment : 'right'
    };
  }

  ngOnDestroy() {
    this.unbindDocumentListeners();
  }

}
