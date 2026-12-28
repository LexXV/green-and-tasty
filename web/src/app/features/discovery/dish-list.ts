import { CurrencyPipe } from '@angular/common';
import { Component, inject, input, signal } from '@angular/core';
import { CatalogPhoto } from '../../shared/catalog-photo';
import { Dialog } from '../../shared/dialog/dialog';
import { ReadState, ReadStatus } from '../../shared/read-state';
import { Catalog, Dish, DishItem } from './catalog';

@Component({
  selector: 'app-dish-list',
  imports: [CurrencyPipe, CatalogPhoto, Dialog, ReadStatus],
  templateUrl: './dish-list.html',
  styleUrl: './dish-list.scss',
})
export class DishList {
  private readonly catalog = inject(Catalog);
  readonly dishes = input.required<DishItem[]>();
  protected readonly selected = signal<DishItem | null>(null);
  protected readonly detail = new ReadState<Dish>();
  protected readonly states = {
    Available: '',
    'On stop': 'On Stop',
    'Out of stock': 'Out Of Stock',
    Unknown: 'Unavailable',
  };

  protected open(item: DishItem) {
    this.selected.set(item);
    this.detail.load(this.catalog.dish(item.id));
  }

  protected close() {
    this.detail.clear();
    this.selected.set(null);
  }
}
