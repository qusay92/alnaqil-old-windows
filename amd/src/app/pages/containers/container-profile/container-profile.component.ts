import { ContainerImagesService } from './../../services/container-images.service';
import { ContainerService } from './../../services/container.service';
import { StatusType } from './../../../models/models';
import { ActivatedRoute, Router } from '@angular/router';
import { Component, OnInit, ViewChild, OnDestroy } from '@angular/core';
import { NgxSpinnerService } from 'ngx-spinner';
import { environment } from 'environments/environment';
import { BaseComponent } from 'app/pages/base/base.component';
import { TranslateService } from '@ngx-translate/core';
import { LoginService } from 'app/services/login.service';
import { ResourcesService } from 'app/services/resources.service';
import { Galleria } from 'primeng/galleria';
import { ConfirmationService } from 'primeng/api';
import { ToastrService } from 'ngx-toastr';

@Component({
  selector: 'app-container-profile',
  templateUrl: './container-profile.component.html',
  styleUrls: ['./container-profile.component.scss']
})
export class ContainerProfileComponent extends BaseComponent implements OnInit, OnDestroy {

  containerId: number;
  cardTitle = '';
  container: any;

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

  activeIndex: number = 0;
  showThumbnails: boolean;
  fullscreen: boolean = false;
  onFullScreenListener: any;

  @ViewChild('galleria') galleria: Galleria;

  constructor(private spinner: NgxSpinnerService,
    private confirmationService: ConfirmationService,
    private toastr: ToastrService,
    private router: Router,
    private activatedRoute: ActivatedRoute,
    private containerService: ContainerService,
    private containerImagesSerice: ContainerImagesService,
    public translate: TranslateService,
    loginService: LoginService,
    resource: ResourcesService) {
      super(loginService, translate, resource);
      this.PermissionCheck();
      this.containerId = parseInt(this.activatedRoute.snapshot.params['id']);
    }

  ngOnInit() {
    this.GetContainerById();
  }

  GetContainerById() {
    this.spinner.show();
    this.containerService.GetContainerById(this.containerId).subscribe(res => {
      this.cardTitle = res.data.name;
      this.container = res.data;
      this.getImages();
    }, err => {
      this.spinner.hide();
    });
  }

  getImages() {
    this.images = [];
    this.containerImagesSerice.getImagesByContainer(this.containerId).subscribe(response => {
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

  back() {
    this.router.navigate(['/containers']);
  }

  download() {
    const a = document.createElement('a');
    for (let i = 0 ; i < this.images.length ; i++) {
      a.href = this.images[i].previewImageSrc;
      a.download = this.images[i].title;
      a.click();
    }
  }

  deleteImage(image) {
    if (image && image.id && image.id > 0) {
      this.translate.get('areyousureyouwanttodeletethisimage?').subscribe(tr => {
        this.confirmationService.confirm({
          message: tr,
          accept: () => {
            this.containerImagesSerice.DeleteContainerImage(image.id).subscribe(res => {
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
          this.containerImagesSerice.DeleteAllImages(this.containerId).subscribe(res => {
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

  ngOnDestroy() {
    this.unbindDocumentListeners();
  }

}
