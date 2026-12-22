import { type RouteLocationRaw } from "vue-router";
export class BreadcrumbValue{
    text: string = "";
    link: RouteLocationRaw | string = "";
    constructor(p?: Partial<BreadcrumbValue>) {
        if (p)
            Object.assign(this, p);
    }
}