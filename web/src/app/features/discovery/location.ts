import { Component, inject } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { tap } from 'rxjs';
import { CatalogPhoto } from '../../shared/catalog-photo';
import { ReadState, ReadStatus } from '../../shared/read-state';
import { Catalog, DishItem, Venue } from './catalog';
import { DishList } from './dish-list';
import { Reviews } from './reviews';

@Component({
  imports: [RouterLink, CatalogPhoto, DishList, ReadStatus, Reviews],
  templateUrl: './location.html',
  styleUrls: ['./discovery.scss', './location.scss'],
})
export class LocationPage {
  private readonly catalog = inject(Catalog);
  protected readonly location = new ReadState<Venue>();
  protected readonly specialties = new ReadState<DishItem[]>();

  constructor() {
    inject(ActivatedRoute)
      .paramMap.pipe(takeUntilDestroyed())
      .subscribe((params) => {
        const id = params.get('id')!;
        this.specialties.clear();
        this.location.load(
          this.catalog
            .location(id)
            .pipe(tap(() => this.specialties.load(this.catalog.specialties(id)))),
        );
      });
  }
}
