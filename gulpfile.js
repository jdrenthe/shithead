const
    gulp = require('gulp'),
    sass = require('gulp-sass')(require('sass')),
    cssmin = require('gulp-cssmin'),
    jsmin = require('gulp-jsmin'),
    rename = require('gulp-rename'),
    concat = require('gulp-concat'),
    terser = require("gulp-terser"),
    ts = require('gulp-typescript'),
    tsProject = ts.createProject("tsconfig.json"),
    suffix = '.0.1.1.min';

gulp.task('sass',
    /**
     * Compiles the sass to .min.css.
     * @returns {css};
     * */
    function () {
        return gulp
            .src('./src/Shithead.Server/Style/*.scss')
            .pipe(sass().on('error', sass.logError))
            .pipe(cssmin())
            .pipe(rename({ suffix: suffix }))
            .pipe(gulp.dest('./src/Shithead.Server/wwwroot/css'));
    });

gulp.task('watch-sass',
    /**
     * Watches for changes in the 'Style' folder.
     * When a changes has bin saved the 'sass' task is called.
     * */
    function () {
        gulp.watch('./src/Shithead.Server/Style/**/*.scss', gulp.series('sass'));
    });

gulp.task('scripts',
    /**
     * Compiles Typescript to .min.js
     * @returns
     */
    function () {
        return tsProject
            .src()
            .pipe(tsProject()).js
            .pipe(rename((path) => {
                path.basename += suffix;
            }))
            /*.pipe(terser())*/
            .pipe(gulp.dest("./src/Shithead.Server/wwwroot/js"));
    });

gulp.task('watch-scripts',
    /**
     * Watches for changes in the 'Scripts' folder.
     * When a changes has bin saved the 'scripts' task is called.
     */
    function () {
        gulp.watch("./src/Shithead.Server/Scripts/**/*.ts", gulp.series('scripts'))
    });
