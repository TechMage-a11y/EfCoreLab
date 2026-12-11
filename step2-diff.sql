START TRANSACTION;

COMMENT ON TABLE "Categories" IS 'Иерархический справочник категорий курсов';

ALTER TABLE "Teachers" ALTER COLUMN "FullName" TYPE character varying(120);

ALTER TABLE "Teachers" ALTER COLUMN "Email" TYPE character varying(256);

ALTER TABLE "Students" ALTER COLUMN "FullName" TYPE character varying(120);

ALTER TABLE "Students" ALTER COLUMN "Email" TYPE character varying(256);

ALTER TABLE "StudentProfiles" ALTER COLUMN "City" TYPE character varying(120);

ALTER TABLE "StudentProfiles" ALTER COLUMN "Bio" TYPE character varying(1000);

ALTER TABLE "Enrollments" ALTER COLUMN "FinalGrade" TYPE numeric(3,2);

ALTER TABLE "Courses" ALTER COLUMN "UnitPrice" TYPE numeric(12,4);

ALTER TABLE "Courses" ALTER COLUMN "Title" TYPE character varying(150);

ALTER TABLE "Courses" ALTER COLUMN "Description" TYPE character varying(2000);

ALTER TABLE "Courses" ALTER COLUMN "Code" TYPE character varying(16);

ALTER TABLE "Categories" ALTER COLUMN "Title" TYPE character varying(80);

ALTER TABLE "Categories" ALTER COLUMN "Slug" TYPE character varying(80);

CREATE UNIQUE INDEX "UX_Teachers_Email" ON "Teachers" ("Email");

CREATE UNIQUE INDEX "UX_Students_Email" ON "Students" ("Email");

INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
VALUES ('20261211065158_Step2_Annotations', '8.0.11');

COMMIT;

