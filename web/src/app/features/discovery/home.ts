import { Component, inject } from '@angular/core';
import { RouterLink, RouterOutlet } from '@angular/router';
import { CatalogPhoto } from '../../shared/catalog-photo';
import { ReadState, ReadStatus } from '../../shared/read-state';
import { Catalog } from './catalog';
import { DishList } from './dish-list';

@Component({
  imports: [RouterLink, RouterOutlet, CatalogPhoto, DishList, ReadStatus],
  templateUrl: './home.html',
  styleUrls: ['./discovery.scss', './home.scss'],
})
export class Home {
  private readonly catalog = inject(Catalog);
  protected readonly popular = new ReadState(this.catalog.popular());
  protected readonly locations = new ReadState(this.catalog.locations());
}
