import { extend } from 'jquery';

export class BaseModel {
    id: number;
    creationUserId?: number;
    creationDate?: Date;
    modificationUserId?: number;
    modificationDate?: Date;
}

export class ResponseResult<T> {
    data: T;
    status: StatusType;
    errors: string[];
}

export class LoginResonse {
    id: number;
    name: string;
    type: UserType;
    token: string;
}

export class Complaint {
    id: number;
    description: string;
    status: ComplaintStatus;
    type: ComplaintType;
    userId: number;
    statusStr: number;
    typeStr: number;
    username: string;
}

export class Auto extends BaseModel {
    name: string;
    brandId: number;
    description: string;
    model: string;
    vinNo: string;
    type: number;
    color: string;
    engine: string;
    lot: string;
    carName: string;
    buyingAccountId?: number;
    remainingPayment?: number;
    buyerId?: number;
    loadPortId: number;
    auctionId: number;
    cityId: number;
    destinationId: number;
    containerId?: number;
    buyDate: Date;
    arrivalDate?: Date;
    carStatus: number;
    paperStatus?: number;
    displayStatus: number;
    isArchive: number;
}

export class Container extends BaseModel {
    name: string;
    serialNumber: string;
    departurePortId: number;
    destinationId: number;
    bookNo: string;
    departureDate: Date;
    arrivalDate?: Date;
    shippingCompanyId?: number;
    status?: number;
    isArchive?: number;
    autoIds: number[];
}

export class User extends BaseModel {
    name: string;
    userName: string;
    address: string;
    mobile: string;
    password: string;
    type: UserType;
    groupId: number;
}

export class PaymentDetails {
    id: number;
    cashType: number;
    buyType: number;
    notes: string;
    payDate: Date;
    amount: number;
    paymentId: number;
}

export class Payment extends BaseModel {
    paymentType: number;
    totalAmount: number;
    autoId: number;
}

export enum StatusType {
    Failed = 0,
    Success = 1
}

export enum UserType {
    Admin = 1,
    SuperiorAdmin = 2,
    Client = 3
}

export enum ComplaintStatus {
    Pending = 1,
    Resolved = 2,
    Dismissed = 3
}

export enum ComplaintType {
    Complaint = 1,
    GeneralQuery = 2
}

export enum PaymentType {
    Credit = 1,
    Debit = 2
}

export enum CarStatus {
    BoughtNew = 1,
    AwaitingLoad = 2,
    Loaded = 3
}

export class LookupValue {
    id: number;
    name: string;
    code: string;
    lookupId: number;
}

export enum Role {
    Client = 'Client',
    Admin = 'Admin',
    SuperiorAdmin = 'Superior Admin',
}

export class ResourceParamDto {
    key: string;
    english: string;
    arabic: string;
}
